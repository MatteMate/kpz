namespace Lab3.Adapter
{
    // Existing Logger class
    public class Logger
    {
        public void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG] {message}");
            Console.ResetColor();
        }

        public void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }

        public void Warn(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[WARN] {message}");
            Console.ResetColor();
        }
    }

    // Existing FileWriter class
    public class FileWriter
    {
        private readonly string _filePath;

        public FileWriter(string filePath)
        {
            _filePath = filePath;
        }

        public void Write(string content)
        {
            File.AppendAllText(_filePath, content);
        }

        public void WriteLine(string content)
        {
            File.AppendAllText(_filePath, content + Environment.NewLine);
        }
    }

    // Adapter: FileLogger adapts Logger interface to write to file
    public class FileLogger : Logger
    {
        private readonly FileWriter _fileWriter;

        public FileLogger(string filePath)
        {
            _fileWriter = new FileWriter(filePath);
        }

        public new void Log(string message)
        {
            _fileWriter.WriteLine($"[LOG] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}");
            base.Log(message);
        }

        public new void Error(string message)
        {
            _fileWriter.WriteLine($"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}");
            base.Error(message);
        }

        public new void Warn(string message)
        {
            _fileWriter.WriteLine($"[WARN] {DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}");
            base.Warn(message);
        }
    }
}
