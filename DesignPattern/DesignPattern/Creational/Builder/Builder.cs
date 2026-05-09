using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DesignPattern.Creational.Builder
{
    /// <summary>
    /// Enterprise-grade Builder Pattern with validation, immutability, and fluent API.
    /// Separates the construction of complex objects from their representation.
    /// Benefits: Clearer intent, step-by-step construction, validation at build-time, object immutability.
    /// Suitable for: Configuration objects, DTOs, complex domain objects, SQL query builders, and API request builders.
    /// </summary>

    /// <summary>
    /// Represents a vehicle specification with validation and immutability.
    /// </summary>
    public class Vehicle
    {
        // Properties are read-only after construction
        public string Make { get; }
        public string Model { get; }
        public string Engine { get; }
        public string Transmission { get; }
        public string Color { get; }
        public string Interior { get; }
        public bool HasGPS { get; }
        public bool HasAWD { get; }
        public int Year { get; }
        public decimal Price { get; }
        public string VehicleId { get; }
        public DateTime CreatedAt { get; }

        private Vehicle(string make, string model, string engine, string transmission, 
                       string color, string interior, bool hasGPS, bool hasAWD, 
                       int year, decimal price)
        {
            Make = make;
            Model = model;
            Engine = engine;
            Transmission = transmission;
            Color = color;
            Interior = interior;
            HasGPS = hasGPS;
            HasAWD = hasAWD;
            Year = year;
            Price = price;
            VehicleId = $"Vehicle-{Guid.NewGuid():N}";
            CreatedAt = DateTime.UtcNow;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"╔════════════════════════════════════════╗");
            Console.WriteLine($"║ Vehicle: {Make} {Model,-25} ║");
            Console.WriteLine($"║ ID: {VehicleId,-32} ║");
            Console.WriteLine($"╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Year: {Year,-34} ║");
            Console.WriteLine($"║ Engine: {Engine,-31} ║");
            Console.WriteLine($"║ Transmission: {Transmission,-24} ║");
            Console.WriteLine($"║ Color: {Color,-32} ║");
            Console.WriteLine($"║ Interior: {Interior,-30} ║");
            Console.WriteLine($"║ AWD: {(HasAWD ? "Yes" : "No"),-33} ║");
            Console.WriteLine($"║ GPS: {(HasGPS ? "Yes" : "No"),-33} ║");
            Console.WriteLine($"║ Price: ${Price,-31} ║");
            Console.WriteLine($"║ Created: {CreatedAt:O,-30} ║");
            Console.WriteLine($"╚════════════════════════════════════════╝");
        }

        public static VehicleBuilder CreateBuilder() => new VehicleBuilder();

        // Internal factory method for builder
        internal static Vehicle Create(VehicleBuilder builder) => 
            new Vehicle(
                builder.Make,
                builder.Model,
                builder.Engine,
                builder.Transmission,
                builder.Color,
                builder.Interior,
                builder.HasGPS,
                builder.HasAWD,
                builder.Year,
                builder.Price
            );
    }

    /// <summary>
    /// Fluent Builder for constructing Vehicle instances with validation and default values.
    /// Ensures object consistency and prevents invalid states.
    /// Thread-safe for independent builder instances.
    /// </summary>
    public class VehicleBuilder
    {
        // Properties with default values
        public string Make { get; set; } = "Unknown";
        public string Model { get; set; } = "Unknown";
        public string Engine { get; set; } = "2.0L V4";
        public string Transmission { get; set; } = "Manual";
        public string Color { get; set; } = "White";
        public string Interior { get; set; } = "Cloth";
        public bool HasGPS { get; set; } = false;
        public bool HasAWD { get; set; } = false;
        public int Year { get; set; } = DateTime.Now.Year;
        public decimal Price { get; set; } = 25000M;

        private List<string> _validationErrors = new List<string>();

        public VehicleBuilder WithMake(string make)
        {
            if (string.IsNullOrWhiteSpace(make))
                throw new ArgumentException("Make cannot be null or empty.", nameof(make));
            Make = make;
            return this;
        }

        public VehicleBuilder WithModel(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model cannot be null or empty.", nameof(model));
            Model = model;
            return this;
        }

        public VehicleBuilder WithEngine(string engine)
        {
            if (string.IsNullOrWhiteSpace(engine))
                throw new ArgumentException("Engine cannot be null or empty.", nameof(engine));
            Engine = engine;
            return this;
        }

        public VehicleBuilder WithTransmission(string transmission)
        {
            if (string.IsNullOrWhiteSpace(transmission))
                throw new ArgumentException("Transmission cannot be null or empty.", nameof(transmission));
            var validTransmissions = new[] { "Manual", "Automatic", "CVT", "Electric" };
            if (!validTransmissions.Contains(transmission))
                throw new ArgumentException($"Invalid transmission: {transmission}. Must be one of: {string.Join(", ", validTransmissions)}");
            Transmission = transmission;
            return this;
        }

        public VehicleBuilder WithColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                throw new ArgumentException("Color cannot be null or empty.", nameof(color));
            Color = color;
            return this;
        }

        public VehicleBuilder WithInterior(string interior)
        {
            if (string.IsNullOrWhiteSpace(interior))
                throw new ArgumentException("Interior cannot be null or empty.", nameof(interior));
            Interior = interior;
            return this;
        }

        public VehicleBuilder WithGPS(bool enabled = true)
        {
            HasGPS = enabled;
            return this;
        }

        public VehicleBuilder WithAWD(bool enabled = true)
        {
            HasAWD = enabled;
            return this;
        }

        public VehicleBuilder WithYear(int year)
        {
            if (year < 1900 || year > DateTime.Now.Year + 1)
                throw new ArgumentException($"Year must be between 1900 and {DateTime.Now.Year + 1}.", nameof(year));
            Year = year;
            return this;
        }

        public VehicleBuilder WithPrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.", nameof(price));
            Price = price;
            return this;
        }

        /// <summary>
        /// Validates the builder state and throws if invalid.
        /// </summary>
        private void Validate()
        {
            _validationErrors.Clear();

            if (string.IsNullOrWhiteSpace(Make))
                _validationErrors.Add("Make is required");
            if (string.IsNullOrWhiteSpace(Model))
                _validationErrors.Add("Model is required");
            if (Price <= 0)
                _validationErrors.Add("Price must be greater than zero");

            if (_validationErrors.Any())
                throw new InvalidOperationException($"Validation failed: {string.Join("; ", _validationErrors)}");
        }

        /// <summary>
        /// Builds and returns an immutable Vehicle instance.
        /// Performs validation before construction.
        /// </summary>
        public Vehicle Build()
        {
            Validate();
            return Vehicle.Create(this);
        }
    }

    /// <summary>
    /// Advanced builder for constructing database query builders - Real-world enterprise example.
    /// </summary>
    public class SqlQueryBuilder
    {
        private readonly List<string> _selectColumns = new List<string>();
        private string _fromTable;
        private readonly List<string> _whereConditions = new List<string>();
        private readonly List<string> _joinClauses = new List<string>();
        private readonly List<string> _orderByColumns = new List<string>();
        private int? _limit;
        private int? _offset;

        public SqlQueryBuilder Select(params string[] columns)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentException("At least one column must be specified.");
            _selectColumns.AddRange(columns);
            return this;
        }

        public SqlQueryBuilder SelectAll()
        {
            _selectColumns.Clear();
            _selectColumns.Add("*");
            return this;
        }

        public SqlQueryBuilder From(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be null or empty.");
            _fromTable = tableName;
            return this;
        }

        public SqlQueryBuilder Where(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
                throw new ArgumentException("Condition cannot be null or empty.");
            _whereConditions.Add(condition);
            return this;
        }

        public SqlQueryBuilder Join(string joinClause)
        {
            if (string.IsNullOrWhiteSpace(joinClause))
                throw new ArgumentException("Join clause cannot be null or empty.");
            _joinClauses.Add(joinClause);
            return this;
        }

        public SqlQueryBuilder OrderBy(params string[] columns)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentException("At least one column must be specified.");
            _orderByColumns.AddRange(columns);
            return this;
        }

        public SqlQueryBuilder Limit(int limit)
        {
            if (limit <= 0)
                throw new ArgumentException("Limit must be greater than zero.");
            _limit = limit;
            return this;
        }

        public SqlQueryBuilder Offset(int offset)
        {
            if (offset < 0)
                throw new ArgumentException("Offset cannot be negative.");
            _offset = offset;
            return this;
        }

        /// <summary>
        /// Builds and returns the SQL query as a string.
        /// </summary>
        public string Build()
        {
            if (_selectColumns.Count == 0)
                throw new InvalidOperationException("SELECT columns must be specified.");
            if (string.IsNullOrWhiteSpace(_fromTable))
                throw new InvalidOperationException("FROM table must be specified.");

            var sb = new StringBuilder();

            // SELECT clause
            sb.Append("SELECT ");
            sb.AppendLine(string.Join(", ", _selectColumns));

            // FROM clause
            sb.Append("FROM ").AppendLine(_fromTable);

            // JOIN clauses
            foreach (var join in _joinClauses)
            {
                sb.AppendLine(join);
            }

            // WHERE clauses
            if (_whereConditions.Count > 0)
            {
                sb.Append("WHERE ");
                sb.AppendLine(string.Join(" AND ", _whereConditions));
            }

            // ORDER BY clause
            if (_orderByColumns.Count > 0)
            {
                sb.Append("ORDER BY ");
                sb.AppendLine(string.Join(", ", _orderByColumns));
            }

            // LIMIT clause
            if (_limit.HasValue)
            {
                sb.Append("LIMIT ").Append(_limit);
                if (_offset.HasValue)
                    sb.Append(" OFFSET ").Append(_offset);
                sb.AppendLine();
            }

            return sb.ToString().Trim();
        }
    }
}
