using Lab2.FactoryMethod;
using Lab2.AbstractFactory;
using Lab2.Singleton;
using Lab2.Prototype;
using Lab2.Builder;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        RunFactoryMethodDemo();
        RunAbstractFactoryDemo();
        RunSingletonDemo();
        RunPrototypeDemo();
        RunBuilderDemo();
    }

    static void RunFactoryMethodDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 1: Factory Method — Video Provider Subscriptions");
        Console.WriteLine(new string('=', 60));

        SubscriptionCreator[] creators = { new WebSite(), new MobileApp(), new ManagerCall() };
        string[] types = { "domestic", "educational", "premium" };

        foreach (var creator in creators)
        {
            foreach (var type in types)
            {
                var sub = creator.PurchaseSubscription(type);
                sub.ShowInfo();
            }
        }
    }

    static void RunAbstractFactoryDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 2: Abstract Factory — Tech Device Factory");
        Console.WriteLine(new string('=', 60));

        IDeviceFactory[] factories = { new IProneFactory(), new KiaomiFactory(), new BalaxyFactory() };

        foreach (var factory in factories)
        {
            Console.WriteLine($"\n--- {factory.GetType().Name} ---");
            var laptop = factory.CreateLaptop();
            var netbook = factory.CreateNetbook();
            var ebook = factory.CreateEBook();
            var phone = factory.CreateSmartphone();

            laptop.ShowSpecs();
            netbook.ShowSpecs();
            ebook.ShowSpecs();
            phone.ShowSpecs();
        }
    }

    static void RunSingletonDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 3: Singleton — Authenticator");
        Console.WriteLine(new string('=', 60));

        Authenticator.Reset();

        var tasks = new List<Task<Authenticator>>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(Task.Run(() => Authenticator.Instance));
        }
        Task.WaitAll(tasks.ToArray());

        Console.WriteLine($"\nAll instances are the same: {tasks.All(t => ReferenceEquals(t.Result, tasks[0].Result))}");

        var auth = Authenticator.Instance;
        auth.Authenticate("admin", "password123");
        auth.Authenticate("guest", "");
    }

    static void RunPrototypeDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 4: Prototype — Virus Family");
        Console.WriteLine(new string('=', 60));

        var grandfather = new Virus("Alpha-01", "Coronavirus", 0.85, 365);

        var parent1 = new Virus("Beta-01", "Coronavirus", 0.72, 200);
        var parent2 = new Virus("Beta-02", "Coronavirus", 0.68, 180);
        grandfather.AddChild(parent1);
        grandfather.AddChild(parent2);

        parent1.AddChild(new Virus("Gamma-01", "Coronavirus", 0.55, 90));
        parent1.AddChild(new Virus("Gamma-02", "Coronavirus", 0.50, 80));
        parent2.AddChild(new Virus("Gamma-03", "Coronavirus", 0.60, 95));

        Console.WriteLine("\n--- Original virus family ---");
        grandfather.ShowFamily();

        var clone = (Virus)grandfather.Clone();
        clone.Name = "Alpha-01-CLONE";
        clone.Children[0].Name = "Beta-01-CLONE";

        Console.WriteLine("\n--- Cloned virus family (modified names) ---");
        clone.ShowFamily();

        Console.WriteLine("\n--- Original is unchanged ---");
        grandfather.ShowFamily();
    }

    static void RunBuilderDemo()
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  Task 5: Builder — Character Creator");
        Console.WriteLine(new string('=', 60));

        var director = new CharacterDirector();

        var hero = director.CreateDreamHero(new HeroBuilder());
        hero.ShowInfo();

        var enemy = director.CreateArchEnemy(new EnemyBuilder());
        enemy.ShowInfo();

        Console.WriteLine("\n--- Custom character via fluent interface ---");
        var customHero = new HeroBuilder()
            .SetName("Luna the Swift")
            .SetHeight(170)
            .SetBuild("Agile")
            .SetHairColor("Silver")
            .SetEyeColor("Green")
            .SetClothing("Leather Ranger Armor")
            .AddInventoryItem("Dual Daggers")
            .AddInventoryItem("Grappling Hook")
            .SetSpecialAbility("Invisibility")
            .AddDeed("Freed prisoners from the dark dungeon")
            .Build();
        customHero.ShowInfo();
    }
}
