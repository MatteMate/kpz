namespace Lab3.Flyweight
{
    // Flyweight: stores shared tag configuration
    public class TagFlyweight
    {
        public string TagName { get; }
        public Composite.DisplayType Display { get; }
        public Composite.ClosingType Closing { get; }
        public List<string> CssClasses { get; }

        public TagFlyweight(string tagName, Composite.DisplayType display, Composite.ClosingType closing, List<string>? cssClasses = null)
        {
            TagName = tagName;
            Display = display;
            Closing = closing;
            CssClasses = cssClasses ?? new List<string>();
        }
    }

    // Flyweight Factory
    public class TagFlyweightFactory
    {
        private readonly Dictionary<string, TagFlyweight> _flyweights = new();

        public TagFlyweight GetFlyweight(string tagName, Composite.DisplayType display, Composite.ClosingType closing, List<string>? cssClasses = null)
        {
            string key = $"{tagName}_{display}_{closing}_{string.Join(",", cssClasses ?? new List<string>())}";
            if (!_flyweights.ContainsKey(key))
            {
                _flyweights[key] = new TagFlyweight(tagName, display, closing, cssClasses);
            }
            return _flyweights[key];
        }

        public int FlyweightCount => _flyweights.Count;
    }

    // Lightweight element node using flyweight
    public class LightElementNodeFlyweight : Composite.LightNode
    {
        private readonly TagFlyweight _flyweight;
        private readonly List<Composite.LightNode> _children = new();

        public LightElementNodeFlyweight(TagFlyweight flyweight)
        {
            _flyweight = flyweight;
        }

        public string TagName => _flyweight.TagName;
        public override int ChildCount => _children.Count;

        public void AddChild(Composite.LightNode child)
        {
            _children.Add(child);
        }

        public override string InnerHTML
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                foreach (var child in _children)
                {
                    sb.Append(child.OuterHTML);
                }
                return sb.ToString();
            }
        }

        public override string OuterHTML
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                sb.Append($"<{_flyweight.TagName}");
                if (_flyweight.CssClasses.Count > 0)
                {
                    sb.Append($" class=\"{string.Join(" ", _flyweight.CssClasses)}\"");
                }
                if (_flyweight.Closing == Composite.ClosingType.Single)
                {
                    sb.Append(" />");
                }
                else
                {
                    sb.Append('>');
                    sb.Append(InnerHTML);
                    sb.Append($"</{_flyweight.TagName}>");
                }
                if (_flyweight.Display == Composite.DisplayType.Block)
                {
                    sb.AppendLine();
                }
                return sb.ToString();
            }
        }
    }

    // Book to HTML converter
    public static class BookToHtmlConverter
    {
        public static (Composite.LightElementNode root, long memoryWithout) ConvertWithoutFlyweight(string[] lines)
        {
            var root = new Composite.LightElementNode("div", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                Composite.LightElementNode element;

                if (i == 0)
                {
                    element = new Composite.LightElementNode("h1", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }
                else if (line.Length < 20)
                {
                    element = new Composite.LightElementNode("h2", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }
                else if (line.Length > 0 && char.IsWhiteSpace(line[0]))
                {
                    element = new Composite.LightElementNode("blockquote", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }
                else
                {
                    element = new Composite.LightElementNode("p", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }

                element.AddChild(new Composite.LightTextNode(line));
                root.AddChild(element);
            }

            long memory = GC.GetTotalMemory(true);
            return (root, memory);
        }

        public static (Composite.LightNode root, long memoryWith, int flyweightCount) ConvertWithFlyweight(string[] lines)
        {
            var factory = new TagFlyweightFactory();
            var rootFw = factory.GetFlyweight("div", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
            var rootNode = new LightElementNodeFlyweight(rootFw);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                TagFlyweight fw;

                if (i == 0)
                {
                    fw = factory.GetFlyweight("h1", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }
                else if (line.Length < 20)
                {
                    fw = factory.GetFlyweight("h2", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }
                else if (line.Length > 0 && char.IsWhiteSpace(line[0]))
                {
                    fw = factory.GetFlyweight("blockquote", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }
                else
                {
                    fw = factory.GetFlyweight("p", Composite.DisplayType.Block, Composite.ClosingType.WithClosingTag);
                }

                var element = new LightElementNodeFlyweight(fw);
                element.AddChild(new Composite.LightTextNode(line));
                rootNode.AddChild(element);
            }

            long memory = GC.GetTotalMemory(true);
            return (rootNode, memory, factory.FlyweightCount);
        }
    }
}
