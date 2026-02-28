namespace Lab4.Memento
{
    // Memento: stores the state
    public class TextDocumentMemento
    {
        public string Content { get; }
        public DateTime Timestamp { get; }

        internal TextDocumentMemento(string content)
        {
            Content = content;
            Timestamp = DateTime.Now;
        }
    }

    // Originator: the document
    public class TextDocument
    {
        private string _content = "";

        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                Console.WriteLine($"[Document] Content changed to: \"{_content}\"");
            }
        }

        public TextDocumentMemento Save()
        {
            Console.WriteLine("[Document] Saving state...");
            return new TextDocumentMemento(_content);
        }

        public void Restore(TextDocumentMemento memento)
        {
            _content = memento.Content;
            Console.WriteLine($"[Document] State restored to: \"{_content}\" (from {memento.Timestamp:HH:mm:ss})");
        }
    }

    // Caretaker: manages history
    public class TextEditor
    {
        private readonly TextDocument _document = new();
        private readonly Stack<TextDocumentMemento> _history = new();

        public string Content
        {
            get => _document.Content;
            set
            {
                // Save current state before making changes
                _history.Push(_document.Save());
                _document.Content = value;
            }
        }

        public void Undo()
        {
            if (_history.Count > 0)
            {
                var memento = _history.Pop();
                _document.Restore(memento);
                Console.WriteLine("[Editor] Undo successful.");
            }
            else
            {
                Console.WriteLine("[Editor] Nothing to undo.");
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine($"\n[Editor] History stack size: {_history.Count}");
            Console.WriteLine($"[Editor] Current content: \"{_document.Content}\"");
        }
    }
}
