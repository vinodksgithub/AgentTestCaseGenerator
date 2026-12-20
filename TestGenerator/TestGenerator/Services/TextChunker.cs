using System.Text;

namespace AgenticAI.Services;

/// <summary>Splits long documents into chunks that fit comfortably in one model request.</summary>
public static class TextChunker
{
    public static IReadOnlyList<string> Split(string text, int maxChars = 12000)
    {
        var chunks = new List<string>();
        var current = new StringBuilder();

        foreach (string rawLine in text.Split('\n'))
        {
            string line = rawLine.TrimEnd('\r');

            // A single huge line: slice it so no chunk exceeds the limit.
            if (line.Length > maxChars)
            {
                Flush();
                for (int i = 0; i < line.Length; i += maxChars)
                    chunks.Add(line.Substring(i, Math.Min(maxChars, line.Length - i)));
                continue;
            }

            if (current.Length + line.Length + 1 > maxChars)
                Flush();

            current.AppendLine(line);
        }

        Flush();
        return chunks;

        void Flush()
        {
            if (current.Length == 0) return;
            string chunk = current.ToString().Trim();
            if (chunk.Length > 0) chunks.Add(chunk);
            current.Clear();
        }
    }
}
