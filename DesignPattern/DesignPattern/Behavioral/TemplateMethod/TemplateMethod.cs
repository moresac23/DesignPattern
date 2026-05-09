namespace DesignPattern.Behavioral.TemplateMethod
{
    /// <summary>
    /// Template Method Pattern - Defines the skeleton of an algorithm in a base class, letting subclasses override specific steps.
    /// </summary>
    public abstract class Algorithm
    {
        public void TemplateMethod()
        {
            Step1();
            Step2();
            Step3();
        }

        public abstract void Step1();
        public abstract void Step2();
        public abstract void Step3();
    }

    public class ConcreteAlgorithmA : Algorithm
    {
        public override void Step1()
        {
            Console.WriteLine("ConcreteAlgorithmA: Step 1");
        }

        public override void Step2()
        {
            Console.WriteLine("ConcreteAlgorithmA: Step 2");
        }

        public override void Step3()
        {
            Console.WriteLine("ConcreteAlgorithmA: Step 3");
        }
    }

    public class ConcreteAlgorithmB : Algorithm
    {
        public override void Step1()
        {
            Console.WriteLine("ConcreteAlgorithmB: Step 1");
        }

        public override void Step2()
        {
            Console.WriteLine("ConcreteAlgorithmB: Step 2");
        }

        public override void Step3()
        {
            Console.WriteLine("ConcreteAlgorithmB: Step 3");
        }
    }

    // Data Processing example
    public abstract class DataProcessor
    {
        public void Process(string filePath)
        {
            ReadData(filePath);
            ParseData();
            ValidateData();
            SaveData();
        }

        protected abstract void ReadData(string filePath);
        protected abstract void ParseData();
        protected abstract void ValidateData();
        protected abstract void SaveData();
    }

    public class CSVDataProcessor : DataProcessor
    {
        private string _data;

        protected override void ReadData(string filePath)
        {
            Console.WriteLine($"Reading CSV data from {filePath}");
            _data = "CSV data";
        }

        protected override void ParseData()
        {
            Console.WriteLine("Parsing CSV data");
        }

        protected override void ValidateData()
        {
            Console.WriteLine("Validating CSV data");
        }

        protected override void SaveData()
        {
            Console.WriteLine("Saving CSV data to database");
        }
    }

    public class XMLDataProcessor : DataProcessor
    {
        private string _data;

        protected override void ReadData(string filePath)
        {
            Console.WriteLine($"Reading XML data from {filePath}");
            _data = "XML data";
        }

        protected override void ParseData()
        {
            Console.WriteLine("Parsing XML data");
        }

        protected override void ValidateData()
        {
            Console.WriteLine("Validating XML data");
        }

        protected override void SaveData()
        {
            Console.WriteLine("Saving XML data to database");
        }
    }

    public class JSONDataProcessor : DataProcessor
    {
        private string _data;

        protected override void ReadData(string filePath)
        {
            Console.WriteLine($"Reading JSON data from {filePath}");
            _data = "JSON data";
        }

        protected override void ParseData()
        {
            Console.WriteLine("Parsing JSON data");
        }

        protected override void ValidateData()
        {
            Console.WriteLine("Validating JSON data");
        }

        protected override void SaveData()
        {
            Console.WriteLine("Saving JSON data to database");
        }
    }
}
