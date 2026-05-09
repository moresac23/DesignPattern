namespace DesignPattern.Behavioral.Memento
{
    /// <summary>
    /// Memento Pattern - Captures and externalizes an object's internal state without violating encapsulation.
    /// </summary>
    public class Memento
    {
        public string State { get; private set; }

        public Memento(string state)
        {
            State = state;
        }
    }

    public class Originator
    {
        private string _state;

        public string State
        {
            get { return _state; }
            set
            {
                _state = value;
                Console.WriteLine($"Originator: State set to {_state}");
            }
        }

        public Memento CreateMemento()
        {
            return new Memento(_state);
        }

        public void RestoreMemento(Memento memento)
        {
            _state = memento.State;
            Console.WriteLine($"Originator: State restored to {_state}");
        }
    }

    public class Caretaker
    {
        private List<Memento> _mementos = new List<Memento>();

        public void Save(Memento memento)
        {
            _mementos.Add(memento);
            Console.WriteLine($"Caretaker: Saved state. Total saves: {_mementos.Count}");
        }

        public Memento Restore(int index)
        {
            if (index >= 0 && index < _mementos.Count)
            {
                return _mementos[index];
            }
            throw new IndexOutOfRangeException("Invalid save index");
        }

        public int SaveCount => _mementos.Count;
    }

    // Text Editor with Undo/Redo
    public class TextMemento
    {
        public string Content { get; private set; }

        public TextMemento(string content)
        {
            Content = content;
        }
    }

    public class TextEditor
    {
        private string _content = "";

        public string Content
        {
            get { return _content; }
            set { _content = value; }
        }

        public TextMemento Save()
        {
            return new TextMemento(_content);
        }

        public void Restore(TextMemento memento)
        {
            _content = memento.Content;
        }

        public void Type(string text)
        {
            _content += text;
            Console.WriteLine($"Text typed. Current content: {_content}");
        }

        public void Delete()
        {
            if (_content.Length > 0)
            {
                _content = _content.Substring(0, _content.Length - 1);
                Console.WriteLine($"Text deleted. Current content: {_content}");
            }
        }
    }

    public class TextEditorHistory
    {
        private Stack<TextMemento> _undoStack = new Stack<TextMemento>();
        private Stack<TextMemento> _redoStack = new Stack<TextMemento>();
        private TextEditor _editor;

        public TextEditorHistory(TextEditor editor)
        {
            _editor = editor;
        }

        public void SaveState()
        {
            _undoStack.Push(_editor.Save());
            _redoStack.Clear();
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                _redoStack.Push(_editor.Save());
                _editor.Restore(_undoStack.Pop());
                Console.WriteLine("Undo performed");
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                _undoStack.Push(_editor.Save());
                _editor.Restore(_redoStack.Pop());
                Console.WriteLine("Redo performed");
            }
        }
    }
}
