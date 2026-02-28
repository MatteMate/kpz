namespace Lab4.ChainOfResponsibility
{
    // Base handler
    public abstract class SupportHandler
    {
        protected SupportHandler? _nextHandler;

        public SupportHandler SetNext(SupportHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public abstract bool Handle();
    }

    // Level 1: Language selection
    public class LanguageHandler : SupportHandler
    {
        public override bool Handle()
        {
            Console.WriteLine("\n=== Welcome to Customer Support ===");
            Console.WriteLine("Please select your language:");
            Console.WriteLine("1. English");
            Console.WriteLine("2. Ukrainian");
            Console.WriteLine("3. Polish");
            Console.Write("Your choice: ");

            string? input = Console.ReadLine();
            if (input == "1" || input == "2" || input == "3")
            {
                string lang = input switch { "1" => "English", "2" => "Ukrainian", _ => "Polish" };
                Console.WriteLine($"Language set to: {lang}");
                return _nextHandler?.Handle() ?? false;
            }
            Console.WriteLine("Invalid choice. Please try again.");
            return false;
        }
    }

    // Level 2: Category selection
    public class CategoryHandler : SupportHandler
    {
        public override bool Handle()
        {
            Console.WriteLine("\nPlease select your issue category:");
            Console.WriteLine("1. Billing & Payments");
            Console.WriteLine("2. Technical Support");
            Console.WriteLine("3. Account Management");
            Console.WriteLine("4. General Inquiry");
            Console.Write("Your choice: ");

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    Console.WriteLine("\n>> Connecting to Billing Department...");
                    Console.WriteLine(">> Your issue has been forwarded to a billing specialist.");
                    return true;
                case "2":
                case "3":
                case "4":
                    return _nextHandler?.Handle() ?? false;
                default:
                    Console.WriteLine("Invalid choice.");
                    return false;
            }
        }
    }

    // Level 3: Urgency level
    public class UrgencyHandler : SupportHandler
    {
        public override bool Handle()
        {
            Console.WriteLine("\nHow urgent is your issue?");
            Console.WriteLine("1. Critical (service down)");
            Console.WriteLine("2. High (major feature broken)");
            Console.WriteLine("3. Medium (minor issue)");
            Console.WriteLine("4. Low (question/suggestion)");
            Console.Write("Your choice: ");

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    Console.WriteLine("\n>> CRITICAL: Escalating to senior engineer immediately!");
                    return true;
                case "2":
                    Console.WriteLine("\n>> HIGH: Assigning to priority support queue.");
                    return true;
                case "3":
                case "4":
                    return _nextHandler?.Handle() ?? false;
                default:
                    Console.WriteLine("Invalid choice.");
                    return false;
            }
        }
    }

    // Level 4: Specific issue
    public class SpecificIssueHandler : SupportHandler
    {
        public override bool Handle()
        {
            Console.WriteLine("\nPlease describe your issue more specifically:");
            Console.WriteLine("1. Password reset");
            Console.WriteLine("2. Connectivity problems");
            Console.WriteLine("3. Feature request");
            Console.WriteLine("4. Other");
            Console.Write("Your choice: ");

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    Console.WriteLine("\n>> Redirecting to automated password reset...");
                    Console.WriteLine(">> A reset link has been sent to your email.");
                    return true;
                case "2":
                    Console.WriteLine("\n>> Running diagnostics...");
                    Console.WriteLine(">> A technician will contact you within 30 minutes.");
                    return true;
                case "3":
                    Console.WriteLine("\n>> Your request has been logged and forwarded to the product team.");
                    return true;
                case "4":
                    Console.WriteLine("\n>> Connecting you to a general support agent...");
                    Console.WriteLine(">> Please hold, estimated wait time: 5 minutes.");
                    return true;
                default:
                    Console.WriteLine("Invalid choice.");
                    return false;
            }
        }
    }
}
