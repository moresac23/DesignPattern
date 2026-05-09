namespace DesignPattern.Behavioral.Visitor
{
    /// <summary>
    /// Visitor Pattern - Represents an operation to be performed on the elements of an object structure.
    /// </summary>
    public interface IElement
    {
        void Accept(IVisitor visitor);
    }

    public interface IVisitor
    {
        void Visit(ConcreteElementA element);
        void Visit(ConcreteElementB element);
    }

    public class ConcreteElementA : IElement
    {
        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }

        public string OperationA()
        {
            return "Result of Element A";
        }
    }

    public class ConcreteElementB : IElement
    {
        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }

        public string OperationB()
        {
            return "Result of Element B";
        }
    }

    public class ConcreteVisitor1 : IVisitor
    {
        public void Visit(ConcreteElementA element)
        {
            Console.WriteLine($"ConcreteVisitor1: {element.OperationA()}");
        }

        public void Visit(ConcreteElementB element)
        {
            Console.WriteLine($"ConcreteVisitor1: {element.OperationB()}");
        }
    }

    public class ConcreteVisitor2 : IVisitor
    {
        public void Visit(ConcreteElementA element)
        {
            Console.WriteLine($"ConcreteVisitor2: {element.OperationA()}");
        }

        public void Visit(ConcreteElementB element)
        {
            Console.WriteLine($"ConcreteVisitor2: {element.OperationB()}");
        }
    }

    // Real-world example: Document structure
    public interface IDocumentElement
    {
        void Accept(IDocumentVisitor visitor);
    }

    public interface IDocumentVisitor
    {
        void Visit(Paragraph paragraph);
        void Visit(Image image);
        void Visit(Table table);
    }

    public class Paragraph : IDocumentElement
    {
        public string Text { get; set; }

        public Paragraph(string text)
        {
            Text = text;
        }

        public void Accept(IDocumentVisitor visitor)
        {
            visitor.Visit(this);
        }
    }

    public class Image : IDocumentElement
    {
        public string FilePath { get; set; }

        public Image(string filePath)
        {
            FilePath = filePath;
        }

        public void Accept(IDocumentVisitor visitor)
        {
            visitor.Visit(this);
        }
    }

    public class Table : IDocumentElement
    {
        public int Rows { get; set; }
        public int Columns { get; set; }

        public Table(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
        }

        public void Accept(IDocumentVisitor visitor)
        {
            visitor.Visit(this);
        }
    }

    public class HTMLExportVisitor : IDocumentVisitor
    {
        public void Visit(Paragraph paragraph)
        {
            Console.WriteLine($"<p>{paragraph.Text}</p>");
        }

        public void Visit(Image image)
        {
            Console.WriteLine($"<img src=\"{image.FilePath}\" />");
        }

        public void Visit(Table table)
        {
            Console.WriteLine($"<table rows=\"{table.Rows}\" cols=\"{table.Columns}\"></table>");
        }
    }

    public class PDFExportVisitor : IDocumentVisitor
    {
        public void Visit(Paragraph paragraph)
        {
            Console.WriteLine($"PDF: Adding paragraph with text: {paragraph.Text}");
        }

        public void Visit(Image image)
        {
            Console.WriteLine($"PDF: Adding image from {image.FilePath}");
        }

        public void Visit(Table table)
        {
            Console.WriteLine($"PDF: Adding table with {table.Rows} rows and {table.Columns} columns");
        }
    }

    public class Document
    {
        private List<IDocumentElement> _elements = new List<IDocumentElement>();

        public void AddElement(IDocumentElement element)
        {
            _elements.Add(element);
        }

        public void Export(IDocumentVisitor visitor)
        {
            foreach (var element in _elements)
            {
                element.Accept(visitor);
            }
        }
    }
}
