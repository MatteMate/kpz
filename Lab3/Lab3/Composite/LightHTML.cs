using System.Text;

namespace Lab3.Composite
{
    // Component
    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
        public virtual int ChildCount => 0;

        public override string ToString() => OuterHTML;
    }

    // Leaf
    public class LightTextNode : LightNode
    {
        public string Text { get; }

        public LightTextNode(string text)
        {
            Text = text;
        }

        public override string OuterHTML => Text;
        public override string InnerHTML => Text;
    }

    // Display type
    public enum DisplayType { Block, Inline }

    // Closing type
    public enum ClosingType { Single, WithClosingTag }

    // Composite
    public class LightElementNode : LightNode
    {
        public string TagName { get; }
        public DisplayType Display { get; }
        public ClosingType Closing { get; }
        public List<string> CssClasses { get; }
        private readonly List<LightNode> _children = new();

        // Flyweight: shared tag info
        public LightElementNode(string tagName, DisplayType display, ClosingType closing, List<string>? cssClasses = null)
        {
            TagName = tagName;
            Display = display;
            Closing = closing;
            CssClasses = cssClasses ?? new List<string>();
        }

        public override int ChildCount => _children.Count;

        public void AddChild(LightNode child)
        {
            _children.Add(child);
        }

        public void RemoveChild(LightNode child)
        {
            _children.Remove(child);
        }

        public override string InnerHTML
        {
            get
            {
                var sb = new StringBuilder();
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
                var sb = new StringBuilder();
                sb.Append($"<{TagName}");

                if (CssClasses.Count > 0)
                {
                    sb.Append($" class=\"{string.Join(" ", CssClasses)}\"");
                }

                if (Closing == ClosingType.Single)
                {
                    sb.Append(" />");
                }
                else
                {
                    sb.Append('>');
                    sb.Append(InnerHTML);
                    sb.Append($"</{TagName}>");
                }

                if (Display == DisplayType.Block)
                {
                    sb.AppendLine();
                }

                return sb.ToString();
            }
        }
    }
}
