namespace Lab2.Singleton
{
    public class Authenticator
    {
        private static volatile Authenticator? _instance;
        private static readonly object _lock = new();

        public string SessionId { get; }
        public DateTime CreatedAt { get; }

        protected Authenticator()
        {
            SessionId = Guid.NewGuid().ToString("N")[..8];
            CreatedAt = DateTime.Now;
            Console.WriteLine($"[Authenticator] New instance created. Session: {SessionId}");
        }

        public static Authenticator Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new Authenticator();
                    }
                }
                return _instance;
            }
        }

        public bool Authenticate(string username, string password)
        {
            Console.WriteLine($"[Authenticator:{SessionId}] Authenticating user '{username}'...");
            // Simplified authentication logic
            bool result = !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
            Console.WriteLine(result
                ? $"[Authenticator:{SessionId}] User '{username}' authenticated successfully."
                : $"[Authenticator:{SessionId}] Authentication failed for '{username}'.");
            return result;
        }

        // Reset for testing purposes
        public static void Reset()
        {
            lock (_lock)
            {
                _instance = null;
            }
        }
    }
}
