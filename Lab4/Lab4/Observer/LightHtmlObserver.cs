namespace Lab4.Observer
{
    // Event listener delegate
    public delegate void EventHandler(string eventType, LightNode sender);

    // Base node with event support
    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    public class LightTextNode : LightNode
    {
        public string Text { get; }
        public LightTextNode(string text) { Text = text; }
        public override string OuterHTML => Text;
        public override string InnerHTML => Text;
    }

    public class LightElementNode : LightNode
    {
        public string TagName { get; }
        private readonly List<LightNode> _children = new();
        private readonly Dictionary<string, List<EventHandler>> _eventListeners = new();

        public LightElementNode(string tagName)
        {
            TagName = tagName;
        }

        public void AddChild(LightNode child) => _children.Add(child);

        // Observer pattern: subscribe to events
        public void AddEventListener(string eventType, EventHandler handler)
        {
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType] = new List<EventHandler>();
            }
            _eventListeners[eventType].Add(handler);
            Console.WriteLine($"[{TagName}] Subscribed to '{eventType}' event.");
        }

        // Observer pattern: unsubscribe
        public void RemoveEventListener(string eventType, EventHandler handler)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType].Remove(handler);
            }
        }

        // Trigger event
        public void TriggerEvent(string eventType)
        {
            Console.WriteLine($"[{TagName}] Event '{eventType}' triggered!");
            if (_eventListeners.ContainsKey(eventType))
            {
                foreach (var handler in _eventListeners[eventType])
                {
                    handler(eventType, this);
                }
            }
        }

        public override string InnerHTML
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                foreach (var child in _children)
                    sb.Append(child.OuterHTML);
                return sb.ToString();
            }
        }

        public override string OuterHTML => $"<{TagName}>{InnerHTML}</{TagName}>";
    }
}
