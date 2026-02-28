using Lab3.Adapter;
using Lab3.Decorator;
using Lab3.Bridge;
using Lab3.Proxy;
using Lab3.Composite;
using Lab3.Flyweight;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        RunAdapterDemo();
        RunDecoratorDemo();
        RunBridgeDemo();
        RunProxyDemo();
        RunCompositeDemo();
        RunFlyweightDemo();
    }

    static void RunAdapterDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 1: Adapter — File Logger");
        Console.WriteLine(new string('=', 60));

        string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output.log");

        var consoleLogger = new Logger();
        consoleLogger.Log("This is a console log message");
        consoleLogger.Warn("This is a console warning");
        consoleLogger.Error("This is a console error");

        Console.WriteLine("\n--- File Logger (Adapter) ---");
        var fileLogger = new FileLogger(logFile);
        fileLogger.Log("Application started");
        fileLogger.Warn("Low memory warning");
        fileLogger.Error("Connection timeout");

        Console.WriteLine($"\nLog file written to: {logFile}");
    }

    static void RunDecoratorDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 2: Decorator — RPG Hero Inventory");
        Console.WriteLine(new string('=', 60));

        Hero warrior = new Warrior();
        Console.WriteLine($"Base: {warrior.GetDescription()}");

        warrior = new ArmorDecorator(warrior, "Iron Chestplate", 8);
        Console.WriteLine($"+ Armor: {warrior.GetDescription()}");

        warrior = new WeaponDecorator(warrior, "Steel Sword", 10);
        Console.WriteLine($"+ Weapon: {warrior.GetDescription()}");

        warrior = new ArtifactDecorator(warrior, "Ring of Power", 5, 3);
        Console.WriteLine($"+ Artifact: {warrior.GetDescription()}");

        Console.WriteLine($"\nFinal stats - ATK: {warrior.Attack}, DEF: {warrior.Defense}");

        Console.WriteLine("\n--- Mage with multiple items ---");
        Hero mage = new Mage();
        mage = new WeaponDecorator(mage, "Fire Staff", 15);
        mage = new ArtifactDecorator(mage, "Amulet of Wisdom", 8, 4);
        mage = new ArmorDecorator(mage, "Mage Robes", 3);
        Console.WriteLine(mage.GetDescription());
    }

    static void RunBridgeDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 3: Bridge — Shape Rendering");
        Console.WriteLine(new string('=', 60));

        var vectorRenderer = new VectorRenderer();
        var rasterRenderer = new RasterRenderer();

        Shape[] shapes =
        {
            new Circle(vectorRenderer, 5),
            new Circle(rasterRenderer, 5),
            new Square(vectorRenderer, 10),
            new Square(rasterRenderer, 10),
            new Triangle(vectorRenderer, 8, 6),
            new Triangle(rasterRenderer, 8, 6)
        };

        foreach (var shape in shapes)
        {
            shape.Draw();
        }
    }

    static void RunProxyDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 4: Proxy — Smart Text Reader");
        Console.WriteLine(new string('=', 60));

        // Create a test file
        string testFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test.txt");
        File.WriteAllLines(testFile, new[] { "Hello World", "Line 2", "Line 3 with more text" });

        string restrictedFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "secret.txt");
        File.WriteAllText(restrictedFile, "Top secret content");

        var reader = new SmartTextReader();

        Console.WriteLine("--- SmartTextChecker (logging proxy) ---");
        var checker = new SmartTextChecker(reader);
        var data = checker.ReadFile(testFile);
        Console.WriteLine($"First line, first char: '{data[0][0]}'");

        Console.WriteLine("\n--- SmartTextReaderLocker (access proxy) ---");
        var locker = new SmartTextReaderLocker(reader, @".*secret.*");

        Console.WriteLine("Trying to read regular file:");
        locker.ReadFile(testFile);
        Console.WriteLine("Success!");

        Console.WriteLine("\nTrying to read restricted file:");
        locker.ReadFile(restrictedFile);
    }

    static void RunCompositeDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 5: Composite — LightHTML");
        Console.WriteLine(new string('=', 60));

        // Create a table element
        var table = new LightElementNode("table", DisplayType.Block, ClosingType.WithClosingTag, new List<string> { "data-table" });

        var headerRow = new LightElementNode("tr", DisplayType.Block, ClosingType.WithClosingTag, new List<string> { "header" });
        foreach (var col in new[] { "Name", "Age", "City" })
        {
            var th = new LightElementNode("th", DisplayType.Inline, ClosingType.WithClosingTag);
            th.AddChild(new LightTextNode(col));
            headerRow.AddChild(th);
        }
        table.AddChild(headerRow);

        var data = new[] { ("Alice", "25", "Kyiv"), ("Bob", "30", "Lviv"), ("Charlie", "22", "Odesa") };
        foreach (var (name, age, city) in data)
        {
            var row = new LightElementNode("tr", DisplayType.Block, ClosingType.WithClosingTag);
            foreach (var val in new[] { name, age, city })
            {
                var td = new LightElementNode("td", DisplayType.Inline, ClosingType.WithClosingTag);
                td.AddChild(new LightTextNode(val));
                row.AddChild(td);
            }
            table.AddChild(row);
        }

        Console.WriteLine("--- outerHTML ---");
        Console.WriteLine(table.OuterHTML);
        Console.WriteLine("--- innerHTML ---");
        Console.WriteLine(table.InnerHTML);
        Console.WriteLine($"Child count: {table.ChildCount}");
    }

    static void RunFlyweightDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 6: Flyweight — Book to HTML");
        Console.WriteLine(new string('=', 60));

        string bookPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "pg1513.txt"));
        if (!File.Exists(bookPath))
        {
            bookPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "pg1513.txt"));
        }
        if (!File.Exists(bookPath))
        {
            // Try workspace-level path
            bookPath = @"c:\Users\Shine\Desktop\kpz\Lab3\pg1513.txt";
        }

        Console.WriteLine($"Book file: {bookPath}");
        string[] lines = File.ReadAllLines(bookPath);
        Console.WriteLine($"Total lines in book: {lines.Length}");

        // Without flyweight
        long memBefore = GC.GetTotalMemory(true);
        var (rootNormal, memAfterNormal) = BookToHtmlConverter.ConvertWithoutFlyweight(lines);
        Console.WriteLine($"\n--- Without Flyweight ---");
        Console.WriteLine($"Memory used: ~{memAfterNormal - memBefore:N0} bytes");

        // Force GC to reset
        GC.Collect();
        GC.WaitForPendingFinalizers();

        // With flyweight
        long memBefore2 = GC.GetTotalMemory(true);
        var (rootFlyweight, memAfterFlyweight, fwCount) = BookToHtmlConverter.ConvertWithFlyweight(lines);
        Console.WriteLine($"\n--- With Flyweight ---");
        Console.WriteLine($"Memory used: ~{memAfterFlyweight - memBefore2:N0} bytes");
        Console.WriteLine($"Unique flyweight objects: {fwCount}");

        // Show first few elements
        Console.WriteLine($"\n--- First 10 lines of generated HTML ---");
        string html = rootFlyweight.OuterHTML;
        var htmlLines = html.Split('\n');
        for (int i = 0; i < Math.Min(10, htmlLines.Length); i++)
        {
            Console.WriteLine(htmlLines[i]);
        }
    }
}
