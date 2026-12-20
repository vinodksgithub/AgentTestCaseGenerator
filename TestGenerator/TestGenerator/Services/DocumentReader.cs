using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace AgenticAI.Services;

/// <summary>Extracts plain text from requirement documents.</summary>
public sealed class DocumentReader
{
    public string Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Requirements file not found: {path}");

        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".txt" or ".md" => File.ReadAllText(path),
            ".docx" => ReadDocx(path),
            ".pdf" => ReadPdf(path),
            var ext => throw new NotSupportedException($"Unsupported file type '{ext}'. Use .txt, .md, .docx or .pdf.")
        };
    }

    private static string ReadDocx(string path)
    {
        using WordprocessingDocument doc = WordprocessingDocument.Open(path, false);
        Body? body = doc.MainDocumentPart?.Document?.Body;
        if (body is null) return string.Empty;

        // Descendants also covers paragraphs inside tables.
        IEnumerable<string> lines = body.Descendants<Paragraph>()
            .Select(p => p.InnerText)
            .Where(t => !string.IsNullOrWhiteSpace(t));

        return string.Join(Environment.NewLine, lines);
    }

    private static string ReadPdf(string path)
    {
        var sb = new StringBuilder();
        using PdfDocument pdf = PdfDocument.Open(path);
        foreach (var page in pdf.GetPages())
            sb.AppendLine(page.Text);
        return sb.ToString();
    }
}
