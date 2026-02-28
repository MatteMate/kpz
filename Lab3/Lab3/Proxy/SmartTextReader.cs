using System.Text.RegularExpressions;

namespace Lab3.Proxy
{
    // Subject interface
    public interface ISmartTextReader
    {
        char[][] ReadFile(string filePath);
    }

    // Real subject
    public class SmartTextReader : ISmartTextReader
    {
        public char[][] ReadFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            char[][] result = new char[lines.Length][];
            for (int i = 0; i < lines.Length; i++)
            {
                result[i] = lines[i].ToCharArray();
            }
            return result;
        }
    }

    // Proxy with logging
    public class SmartTextChecker : ISmartTextReader
    {
        private readonly SmartTextReader _reader;

        public SmartTextChecker(SmartTextReader reader)
        {
            _reader = reader;
        }

        public char[][] ReadFile(string filePath)
        {
            Console.WriteLine($"[SmartTextChecker] Opening file: {filePath}");
            var result = _reader.ReadFile(filePath);
            Console.WriteLine($"[SmartTextChecker] File read successfully.");
            Console.WriteLine($"[SmartTextChecker] Total lines: {result.Length}");

            int totalChars = 0;
            foreach (var line in result)
            {
                totalChars += line.Length;
            }
            Console.WriteLine($"[SmartTextChecker] Total characters: {totalChars}");
            Console.WriteLine($"[SmartTextChecker] File closed: {filePath}");
            return result;
        }
    }

    // Proxy with access restriction
    public class SmartTextReaderLocker : ISmartTextReader
    {
        private readonly SmartTextReader _reader;
        private readonly Regex _restrictedPattern;

        public SmartTextReaderLocker(SmartTextReader reader, string restrictedPattern)
        {
            _reader = reader;
            _restrictedPattern = new Regex(restrictedPattern);
        }

        public char[][] ReadFile(string filePath)
        {
            if (_restrictedPattern.IsMatch(filePath))
            {
                Console.WriteLine("Access denied!");
                return Array.Empty<char[]>();
            }
            return _reader.ReadFile(filePath);
        }
    }
}
