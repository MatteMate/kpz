using Lab4.ChainOfResponsibility;
using Lab4.Observer;
using Lab4.Strategy;
using Lab4.Memento;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        RunChainOfResponsibilityDemo();
        RunMediatorDemo();
        RunObserverDemo();
        RunStrategyDemo();
        RunMementoDemo();
    }

    static void RunChainOfResponsibilityDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 1: Chain of Responsibility — Support System");
        Console.WriteLine(new string('=', 60));

        bool resolved = false;
        while (!resolved)
        {
            var language = new LanguageHandler();
            var category = new CategoryHandler();
            var urgency = new UrgencyHandler();
            var specific = new SpecificIssueHandler();

            language.SetNext(category).SetNext(urgency).SetNext(specific);

            resolved = language.Handle();
            if (!resolved)
            {
                Console.WriteLine("\nYour issue was not resolved. Restarting menu...");
            }
        }
        Console.WriteLine("\nThank you for contacting support!");
    }

    static void RunMediatorDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 2: Mediator — Air Traffic Control (refactored)");
        Console.WriteLine(new string('=', 60));

        var centre = new Lab4.Mediator.CommandCentre();

        var runway1 = new Lab4.Mediator.Runway();
        var runway2 = new Lab4.Mediator.Runway();

        var aircraft1 = new Lab4.Mediator.Aircraft("Boeing 737");
        var aircraft2 = new Lab4.Mediator.Aircraft("Airbus A320");
        var aircraft3 = new Lab4.Mediator.Aircraft("Cessna 172");

        centre.RegisterRunway(runway1);
        centre.RegisterRunway(runway2);
        centre.RegisterAircraft(aircraft1);
        centre.RegisterAircraft(aircraft2);
        centre.RegisterAircraft(aircraft3);

        aircraft1.Land();
        aircraft2.Land();
        aircraft3.Land(); // Should be denied — both runways busy

        aircraft1.TakeOff();
        aircraft3.Land(); // Now should succeed
    }

    static void RunObserverDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 3: Observer — LightHTML EventListeners");
        Console.WriteLine(new string('=', 60));

        var div = new LightElementNode("div");
        var button = new LightElementNode("button");
        button.AddChild(new LightTextNode("Click me!"));
        div.AddChild(button);

        // Add event listeners
        Lab4.Observer.EventHandler clickHandler = (eventType, sender) =>
            Console.WriteLine($"  Handler 1: '{eventType}' on <{((LightElementNode)sender).TagName}>");

        Lab4.Observer.EventHandler clickHandler2 = (eventType, sender) =>
            Console.WriteLine($"  Handler 2: Logging '{eventType}' event");

        Lab4.Observer.EventHandler mouseoverHandler = (eventType, sender) =>
            Console.WriteLine($"  Mouseover detected on <{((LightElementNode)sender).TagName}>!");

        button.AddEventListener("click", clickHandler);
        button.AddEventListener("click", clickHandler2);
        button.AddEventListener("mouseover", mouseoverHandler);

        Console.WriteLine($"\nHTML: {div.OuterHTML}");

        Console.WriteLine("\nSimulating events:");
        button.TriggerEvent("click");
        button.TriggerEvent("mouseover");

        Console.WriteLine("\nRemoving handler 2 and clicking again:");
        button.RemoveEventListener("click", clickHandler2);
        button.TriggerEvent("click");
    }

    static void RunStrategyDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 4: Strategy — Image Element");
        Console.WriteLine(new string('=', 60));

        // Local file image
        string tempImg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo.png");
        File.WriteAllBytes(tempImg, new byte[] { 0x89, 0x50, 0x4E, 0x47 }); // Fake PNG header

        var localImage = new ImageElement(tempImg, "Local photo");
        Console.WriteLine($"HTML: {localImage.OuterHTML}");
        localImage.Load();

        Console.WriteLine();

        // Network image
        var networkImage = new ImageElement("https://example.com/images/logo.png", "Remote logo");
        Console.WriteLine($"HTML: {networkImage.OuterHTML}");
        networkImage.Load();
    }

    static void RunMementoDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 5: Memento — Text Editor");
        Console.WriteLine(new string('=', 60));

        var editor = new TextEditor();

        editor.Content = "Hello, World!";
        editor.Content = "Hello, World! How are you?";
        editor.Content = "Hello, World! How are you? I am fine.";
        editor.ShowHistory();

        Console.WriteLine("\n--- Undoing changes ---");
        editor.Undo();
        editor.ShowHistory();

        editor.Undo();
        editor.ShowHistory();

        editor.Undo();
        editor.ShowHistory();

        editor.Undo(); // Nothing to undo
    }
}
