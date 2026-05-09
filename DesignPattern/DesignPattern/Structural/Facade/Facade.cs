namespace DesignPattern.Structural.Facade
{
    /// <summary>
    /// Facade Pattern - Provides a unified, simplified interface to a set of interfaces in a subsystem.
    /// </summary>
    public class SubsystemA
    {
        public void OperationA()
        {
            Console.WriteLine("SubsystemA: OperationA");
        }
    }

    public class SubsystemB
    {
        public void OperationB()
        {
            Console.WriteLine("SubsystemB: OperationB");
        }
    }

    public class SubsystemC
    {
        public void OperationC()
        {
            Console.WriteLine("SubsystemC: OperationC");
        }
    }

    public class Facade
    {
        private SubsystemA _subsystemA = new SubsystemA();
        private SubsystemB _subsystemB = new SubsystemB();
        private SubsystemC _subsystemC = new SubsystemC();

        public void Operation()
        {
            _subsystemA.OperationA();
            _subsystemB.OperationB();
            _subsystemC.OperationC();
        }
    }

    // Real-world example: Computer startup
    public class CPU
    {
        public void Freeze()
        {
            Console.WriteLine("CPU: Freezing processor");
        }

        public void Jump(long position)
        {
            Console.WriteLine($"CPU: Jumping to position {position}");
        }

        public void Execute()
        {
            Console.WriteLine("CPU: Executing");
        }
    }

    public class Memory
    {
        public void Load(long position, string data)
        {
            Console.WriteLine($"Memory: Loading {data} at position {position}");
        }
    }

    public class Drive
    {
        public string Read(long lba, int size)
        {
            Console.WriteLine($"Drive: Reading {size} bytes from {lba}");
            return "BOOT_DATA";
        }
    }

    public class ComputerFacade
    {
        private CPU _cpu;
        private Memory _memory;
        private Drive _drive;

        public ComputerFacade()
        {
            _cpu = new CPU();
            _memory = new Memory();
            _drive = new Drive();
        }

        public void Start()
        {
            Console.WriteLine("Computer starting...");
            _cpu.Freeze();
            string bootData = _drive.Read(0, 1024);
            _memory.Load(0, bootData);
            _cpu.Jump(0);
            _cpu.Execute();
            Console.WriteLine("Computer started successfully");
        }
    }
}
