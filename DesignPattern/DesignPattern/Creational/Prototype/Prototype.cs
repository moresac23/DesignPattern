using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace DesignPattern.Creational.Prototype
{
    /// <summary>
    /// Enterprise-grade Prototype Pattern with deep cloning, change tracking, and versioning.
    /// Creates new objects by copying an existing object (prototype) rather than creating from scratch.
    /// Benefits: Performance optimization, object state preservation, complex object copying, versioning support.
    /// Suitable for: Large object instantiation, undo/redo functionality, configuration cloning, and version control.
    /// </summary>

    /// <summary>
    /// Base interface for prototypical objects with cloning capabilities.
    /// </summary>
    public interface IPrototype<T> where T : class
    {
        T Clone();
        T DeepClone();
        string GetObjectId();
        DateTime GetCreatedAt();
        int GetVersion();
    }

    /// <summary>
    /// Represents a document with change tracking and versioning support.
    /// Supports both shallow and deep cloning for different scenarios.
    /// </summary>
    public class Document : IPrototype<Document>
    {
        public string DocumentId { get; private set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public List<string> Tags { get; private set; }
        public Dictionary<string, string> Metadata { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; set; }
        public int Version { get; private set; }
        public string Author { get; set; }
        public bool IsLocked { get; set; }

        public Document()
        {
            DocumentId = $"Doc-{Guid.NewGuid():N}";
            Tags = new List<string>();
            Metadata = new Dictionary<string, string>();
            CreatedAt = DateTime.UtcNow;
            ModifiedAt = DateTime.UtcNow;
            Version = 1;
        }

        private Document(Document source)
        {
            DocumentId = source.DocumentId;
            Title = source.Title;
            Content = source.Content;
            Tags = new List<string>(source.Tags);
            Metadata = new Dictionary<string, string>(source.Metadata);
            CreatedAt = source.CreatedAt;
            ModifiedAt = source.ModifiedAt;
            Version = source.Version;
            Author = source.Author;
            IsLocked = source.IsLocked;
        }

        /// <summary>
        /// Shallow copy - References to collections are copied (faster, but shared state).
        /// Use when you need a quick snapshot without full independence.
        /// </summary>
        public Document Clone()
        {
            return new Document(this);
        }

        /// <summary>
        /// Deep copy - All nested collections and objects are independently copied.
        /// Use when you need a fully independent copy with no shared state.
        /// </summary>
        public Document DeepClone()
        {
            var deepCopy = new Document
            {
                DocumentId = $"Doc-{Guid.NewGuid():N}", // New ID for deep copy
                Title = this.Title,
                Content = this.Content,
                Tags = this.Tags.ToList(), // Independent list
                Metadata = this.Metadata.ToDictionary(x => x.Key, x => x.Value), // Independent dictionary
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
                Version = 1, // Reset version for new document
                Author = this.Author,
                IsLocked = false
            };
            return deepCopy;
        }

        public string GetObjectId() => DocumentId;
        public DateTime GetCreatedAt() => CreatedAt;
        public int GetVersion() => Version;

        public void IncrementVersion()
        {
            Version++;
            ModifiedAt = DateTime.UtcNow;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"╔════════════════════════════════════════╗");
            Console.WriteLine($"║ Document: {Title,-29} ║");
            Console.WriteLine($"║ ID: {DocumentId,-34} ║");
            Console.WriteLine($"╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Author: {Author,-31} ║");
            Console.WriteLine($"║ Version: {Version,-30} ║");
            Console.WriteLine($"║ Locked: {(IsLocked ? "Yes" : "No"),-31} ║");
            Console.WriteLine($"║ Created: {CreatedAt:O,-30} ║");
            Console.WriteLine($"║ Modified: {ModifiedAt:O,-29} ║");
            if (!string.IsNullOrEmpty(Content))
                Console.WriteLine($"║ Content: {Content.Substring(0, Math.Min(30, Content.Length)),-24} ║");
            if (Tags.Count > 0)
                Console.WriteLine($"║ Tags: {string.Join(", ", Tags.Take(3)),-29} ║");
            Console.WriteLine($"╚════════════════════════════════════════╝");
        }
    }

    /// <summary>
    /// Represents an employee record with change tracking and cloning capability.
    /// Demonstrates prototype pattern for sensitive data (salary, personal info).
    /// </summary>
    public class Employee : IPrototype<Employee>
    {
        public string EmployeeId { get; private set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; private set; }
        public List<string> Skills { get; private set; }
        public Dictionary<string, string> ContactInfo { get; private set; }
        public DateTime HireDate { get; set; }
        public DateTime CreatedAt { get; private set; }
        public int Version { get; private set; }

        public Employee()
        {
            EmployeeId = $"EMP-{Guid.NewGuid():N}";
            Skills = new List<string>();
            ContactInfo = new Dictionary<string, string>();
            CreatedAt = DateTime.UtcNow;
            Version = 1;
            HireDate = DateTime.UtcNow;
        }

        private Employee(Employee source)
        {
            EmployeeId = source.EmployeeId;
            Name = source.Name;
            Department = source.Department;
            Salary = source.Salary;
            Skills = new List<string>(source.Skills);
            ContactInfo = new Dictionary<string, string>(source.ContactInfo);
            HireDate = source.HireDate;
            CreatedAt = source.CreatedAt;
            Version = source.Version;
        }

        /// <summary>
        /// Shallow clone for quick employee profile copies.
        /// </summary>
        public Employee Clone()
        {
            return new Employee(this);
        }

        /// <summary>
        /// Deep clone creates a completely independent employee record.
        /// Useful for template employees or onboarding scenarios.
        /// </summary>
        public Employee DeepClone()
        {
            return new Employee
            {
                EmployeeId = $"EMP-{Guid.NewGuid():N}",
                Name = this.Name,
                Department = this.Department,
                Salary = this.Salary,
                Skills = this.Skills.ToList(),
                ContactInfo = this.ContactInfo.ToDictionary(x => x.Key, x => x.Value),
                HireDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Version = 1
            };
        }

        public string GetObjectId() => EmployeeId;
        public DateTime GetCreatedAt() => CreatedAt;
        public int GetVersion() => Version;

        public void SetSalary(decimal newSalary)
        {
            if (newSalary < 0)
                throw new ArgumentException("Salary cannot be negative.", nameof(newSalary));
            Salary = newSalary;
            Version++;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"╔════════════════════════════════════════╗");
            Console.WriteLine($"║ Employee: {Name,-29} ║");
            Console.WriteLine($"║ ID: {EmployeeId,-34} ║");
            Console.WriteLine($"╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Department: {Department,-27} ║");
            Console.WriteLine($"║ Salary: ${Salary,-33} ║");
            Console.WriteLine($"║ Hire Date: {HireDate:yyyy-MM-dd,-27} ║");
            Console.WriteLine($"║ Version: {Version,-30} ║");
            if (Skills.Count > 0)
                Console.WriteLine($"║ Skills: {string.Join(", ", Skills.Take(2)),-28} ║");
            Console.WriteLine($"╚════════════════════════════════════════╝");
        }
    }

    /// <summary>
    /// Prototype registry for managing and cloning complex object templates.
    /// Implements the Registry variant of the Prototype pattern.
    /// Thread-safe implementation suitable for multi-threaded enterprise applications.
    /// </summary>
    public class PrototypeRegistry<T> where T : class
    {
        private readonly Dictionary<string, T> _prototypes = new Dictionary<string, T>();
        private readonly object _syncLock = new object();

        public void Register(string key, T prototype)
        {
            if (string.IsNullOrWhiteSpace(key) || prototype == null)
                throw new ArgumentException("Key and prototype cannot be null.");

            lock (_syncLock)
            {
                _prototypes[key] = prototype;
            }
        }

        public T GetPrototype(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Key cannot be null or empty.");

            lock (_syncLock)
            {
                if (!_prototypes.TryGetValue(key, out var prototype))
                    throw new KeyNotFoundException($"Prototype '{key}' not found in registry.");
                return prototype;
            }
        }

        public IEnumerable<string> GetRegisteredKeys()
        {
            lock (_syncLock)
            {
                return _prototypes.Keys.ToList();
            }
        }

        public void Unregister(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Key cannot be null or empty.");

            lock (_syncLock)
            {
                _prototypes.Remove(key);
            }
        }
    }

    /// <summary>
    /// Object versioning system using prototype pattern.
    /// Tracks history of object changes through cloning and versioning.
    /// Suitable for audit trails, undo/redo functionality, and historical data analysis.
    /// </summary>
    public class ObjectVersionHistory<T> where T : class, IPrototype<T>
    {
        private readonly List<(T Object, string ChangeDescription, DateTime Timestamp)> _versions;
        private readonly object _syncLock = new object();

        public ObjectVersionHistory(T initialObject, string description = "Initial version")
        {
            _versions = new List<(T, string, DateTime)>
            {
                (initialObject.DeepClone(), description, DateTime.UtcNow)
            };
        }

        public void RecordVersion(T @object, string description)
        {
            if (@object == null || string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Object and description cannot be null.");

            lock (_syncLock)
            {
                _versions.Add((@object.DeepClone(), description, DateTime.UtcNow));
            }
        }

        public T GetVersion(int index)
        {
            lock (_syncLock)
            {
                if (index < 0 || index >= _versions.Count)
                    throw new IndexOutOfRangeException($"Version index {index} is out of range.");
                return _versions[index].Object.DeepClone();
            }
        }

        public T GetLatestVersion()
        {
            lock (_syncLock)
            {
                return _versions[_versions.Count - 1].Object.DeepClone();
            }
        }

        public int GetVersionCount()
        {
            lock (_syncLock)
            {
                return _versions.Count;
            }
        }

        public void PrintHistory()
        {
            lock (_syncLock)
            {
                Console.WriteLine($"\n📜 Version History ({_versions.Count} versions):");
                for (int i = 0; i < _versions.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {_versions[i].ChangeDescription} [{_versions[i].Timestamp:O}]");
                }
            }
        }
    }
}
