namespace Lab2.FactoryMethod
{
    // Product interface
    public interface ISubscription
    {
        string Name { get; }
        decimal MonthlyFee { get; }
        int MinimumPeriodMonths { get; }
        List<string> Channels { get; }
        List<string> Features { get; }
        void ShowInfo();
    }

    // Concrete Products
    public class DomesticSubscription : ISubscription
    {
        public string Name => "Domestic";
        public decimal MonthlyFee => 99.99m;
        public int MinimumPeriodMonths => 1;
        public List<string> Channels => new() { "UA-1", "UA-2", "UA-Culture", "UA-Sport" };
        public List<string> Features => new() { "SD quality", "1 device" };

        public void ShowInfo()
        {
            Console.WriteLine($"=== {Name} Subscription ===");
            Console.WriteLine($"Monthly fee: {MonthlyFee} UAH");
            Console.WriteLine($"Minimum period: {MinimumPeriodMonths} month(s)");
            Console.WriteLine($"Channels: {string.Join(", ", Channels)}");
            Console.WriteLine($"Features: {string.Join(", ", Features)}");
        }
    }

    public class EducationalSubscription : ISubscription
    {
        public string Name => "Educational";
        public decimal MonthlyFee => 149.99m;
        public int MinimumPeriodMonths => 3;
        public List<string> Channels => new() { "Discovery", "National Geographic", "History", "Science" };
        public List<string> Features => new() { "HD quality", "2 devices", "Offline mode" };

        public void ShowInfo()
        {
            Console.WriteLine($"=== {Name} Subscription ===");
            Console.WriteLine($"Monthly fee: {MonthlyFee} UAH");
            Console.WriteLine($"Minimum period: {MinimumPeriodMonths} month(s)");
            Console.WriteLine($"Channels: {string.Join(", ", Channels)}");
            Console.WriteLine($"Features: {string.Join(", ", Features)}");
        }
    }

    public class PremiumSubscription : ISubscription
    {
        public string Name => "Premium";
        public decimal MonthlyFee => 349.99m;
        public int MinimumPeriodMonths => 6;
        public List<string> Channels => new() { "All domestic", "HBO", "Netflix Originals", "Disney+", "Sports Premium" };
        public List<string> Features => new() { "4K quality", "5 devices", "Offline mode", "No ads", "Early access" };

        public void ShowInfo()
        {
            Console.WriteLine($"=== {Name} Subscription ===");
            Console.WriteLine($"Monthly fee: {MonthlyFee} UAH");
            Console.WriteLine($"Minimum period: {MinimumPeriodMonths} month(s)");
            Console.WriteLine($"Channels: {string.Join(", ", Channels)}");
            Console.WriteLine($"Features: {string.Join(", ", Features)}");
        }
    }

    // Creator
    public abstract class SubscriptionCreator
    {
        public abstract ISubscription CreateSubscription(string type);

        public ISubscription PurchaseSubscription(string type)
        {
            Console.WriteLine($"\n[{GetType().Name}] Processing subscription purchase...");
            var subscription = CreateSubscription(type);
            Console.WriteLine($"[{GetType().Name}] Subscription '{subscription.Name}' created successfully!");
            return subscription;
        }
    }

    // Concrete Creators
    public class WebSite : SubscriptionCreator
    {
        public override ISubscription CreateSubscription(string type)
        {
            Console.WriteLine("[WebSite] Creating subscription via website...");
            return type.ToLower() switch
            {
                "domestic" => new DomesticSubscription(),
                "educational" => new EducationalSubscription(),
                "premium" => new PremiumSubscription(),
                _ => throw new ArgumentException($"Unknown subscription type: {type}")
            };
        }
    }

    public class MobileApp : SubscriptionCreator
    {
        public override ISubscription CreateSubscription(string type)
        {
            Console.WriteLine("[MobileApp] Creating subscription via mobile app...");
            Console.WriteLine("[MobileApp] Applying mobile discount...");
            return type.ToLower() switch
            {
                "domestic" => new DomesticSubscription(),
                "educational" => new EducationalSubscription(),
                "premium" => new PremiumSubscription(),
                _ => throw new ArgumentException($"Unknown subscription type: {type}")
            };
        }
    }

    public class ManagerCall : SubscriptionCreator
    {
        public override ISubscription CreateSubscription(string type)
        {
            Console.WriteLine("[ManagerCall] Processing subscription via manager call...");
            Console.WriteLine("[ManagerCall] Manager is verifying your identity...");
            Console.WriteLine("[ManagerCall] Applying personal offer...");
            return type.ToLower() switch
            {
                "domestic" => new DomesticSubscription(),
                "educational" => new EducationalSubscription(),
                "premium" => new PremiumSubscription(),
                _ => throw new ArgumentException($"Unknown subscription type: {type}")
            };
        }
    }
}
