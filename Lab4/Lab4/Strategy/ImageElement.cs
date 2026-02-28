namespace Lab4.Strategy
{
    // Strategy interface
    public interface IImageLoadStrategy
    {
        byte[] LoadImage(string source);
    }

    // Concrete strategy: load from file system
    public class FileSystemImageLoader : IImageLoadStrategy
    {
        public byte[] LoadImage(string source)
        {
            Console.WriteLine($"[FileSystemLoader] Loading image from file: {source}");
            if (File.Exists(source))
            {
                var bytes = File.ReadAllBytes(source);
                Console.WriteLine($"[FileSystemLoader] Loaded {bytes.Length} bytes from file.");
                return bytes;
            }
            Console.WriteLine($"[FileSystemLoader] File not found: {source}");
            return Array.Empty<byte>();
        }
    }

    // Concrete strategy: load from network
    public class NetworkImageLoader : IImageLoadStrategy
    {
        public byte[] LoadImage(string source)
        {
            Console.WriteLine($"[NetworkLoader] Loading image from URL: {source}");
            // Simulated network load
            Console.WriteLine("[NetworkLoader] Simulating network download...");
            byte[] simulatedData = System.Text.Encoding.UTF8.GetBytes($"[Image data from {source}]");
            Console.WriteLine($"[NetworkLoader] Downloaded {simulatedData.Length} bytes.");
            return simulatedData;
        }
    }

    // Context: Image element with strategy selection
    public class ImageElement : Observer.LightNode
    {
        public string Href { get; }
        public string Alt { get; }
        private readonly IImageLoadStrategy _strategy;
        private byte[]? _imageData;

        public ImageElement(string href, string alt = "image")
        {
            Href = href;
            Alt = alt;
            _strategy = IsUrl(href) ? new NetworkImageLoader() : new FileSystemImageLoader();
        }

        private static bool IsUrl(string path)
        {
            return path.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        }

        public byte[] Load()
        {
            _imageData = _strategy.LoadImage(Href);
            return _imageData;
        }

        public override string OuterHTML => $"<img src=\"{Href}\" alt=\"{Alt}\" />";
        public override string InnerHTML => "";
    }
}
