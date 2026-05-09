using System;
using System.Collections.Generic;
using DesignPattern.Behavioral.Command;
using DesignPattern.Behavioral.Observer;
using DesignPattern.Creational.AbstractFactory;
using DesignPattern.Creational.Builder;
using DesignPattern.Creational.FactoryMethod;
using DesignPattern.Creational.Prototype;
using DesignPattern.Creational.Singleton;
using DesignPattern.Structural.Adapter;
using DesignPattern.Structural.Proxy;

namespace ConsoleTestDesignPattern
{
    /// <summary>
    /// Enterprise Design Patterns Demo
    /// Demonstrates production-grade implementations of Gang of Four patterns
    /// with security, performance, and architectural best practices.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  ENTERPRISE-GRADE DESIGN PATTERNS DEMONSTRATION         ║");
            Console.WriteLine("║  Target Audience: System & Solution Architects          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            while (true)
            {
                DisplayMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DemonstrerCreationalPatterns();
                        break;
                    case "2":
                        DemonstrerStructuralPatterns();
                        break;
                    case "3":
                        DemonstrerBehavioralPatterns();
                        break;
                    case "4":
                        Console.WriteLine("\n✓ Thank you for exploring enterprise design patterns!");
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("✗ Invalid choice. Please try again.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static void DisplayMainMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║            DESIGN PATTERN CATEGORIES                    ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ 1. Creational Patterns (Object Creation)                ║");
            Console.WriteLine("║ 2. Structural Patterns (Object Composition)             ║");
            Console.WriteLine("║ 3. Behavioral Patterns (Object Interaction)             ║");
            Console.WriteLine("║ 4. Exit                                                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.Write("Select an option: ");
        }

        // ==================== CREATIONAL PATTERNS ====================

        static void DemonstrerCreationalPatterns()
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║          CREATIONAL PATTERNS                            ║");
                Console.WriteLine("╠════════════════════════════════════════════════════════╣");
                Console.WriteLine("║ 1. Singleton Pattern       (Single Instance)            ║");
                Console.WriteLine("║ 2. Factory Method Pattern  (Configurable Creation)     ║");
                Console.WriteLine("║ 3. Abstract Factory Pattern (Family Creation)          ║");
                Console.WriteLine("║ 4. Builder Pattern         (Complex Construction)      ║");
                Console.WriteLine("║ 5. Prototype Pattern       (Cloning & Versioning)      ║");
                Console.WriteLine("║ 6. Back to Main Menu                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.Write("Select a pattern: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DemoSingleton();
                        break;
                    case "2":
                        DemoFactoryMethod();
                        break;
                    case "3":
                        DemoAbstractFactory();
                        break;
                    case "4":
                        DemoBuilder();
                        break;
                    case "5":
                        DemoPrototype();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void DemoSingleton()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ SINGLETON PATTERN - Enterprise Configuration Manager   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                // Lazy Singleton - Recommended for most scenarios
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 LazySingleton (Modern .NET approach):");
                Console.ResetColor();
                var instance1 = LazySingleton.Instance;
                var instance2 = LazySingleton.Instance;
                Console.WriteLine($"✓ Same instance? {ReferenceEquals(instance1, instance2)}");
                Console.WriteLine($"  Instance ID: {instance1.GetInstanceId()}");
                Console.WriteLine($"  Created at: {instance1.GetCreationTime():O}");

                instance1.RecordMetric("Configuration Read");
                instance1.RecordMetric("Configuration Read");
                instance1.RecordMetric("Database Connected");
                
                var metrics = instance1.GetMetrics();
                Console.WriteLine("\n  📊 Metrics:");
                foreach (var metric in metrics)
                {
                    Console.WriteLine($"    {metric.Key}: {metric.Value}");
                }

                // Static Constructor Singleton - Most efficient
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 StaticConstructorSingleton (Most efficient):");
                Console.ResetColor();
                var staticInstance1 = StaticConstructorSingleton.Instance;
                var staticInstance2 = StaticConstructorSingleton.Instance;
                Console.WriteLine($"✓ Same instance? {ReferenceEquals(staticInstance1, staticInstance2)}");
                Console.WriteLine($"  Instance ID: {staticInstance1.GetInstanceId()}");

                // Double-checked locking
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 DoubleCheckedLockingSingleton (Legacy support):");
                Console.ResetColor();
                var lockedInstance = DoubleCheckedLockingSingleton.Instance;
                Console.WriteLine($"  Instance ID: {lockedInstance.GetInstanceId()}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        static void DemoFactoryMethod()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ FACTORY METHOD - Database Service Factory              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Using parameterized factory with configuration:");
                Console.ResetColor();

                var config = new Dictionary<string, object>
                {
                    { "ConnectionString", "Server=localhost;Database=enterprise;" }
                };

                // Create SQL Server service
                var sqlService = ParameterizedDatabaseServiceFactory.Create("sqlserver", config);
                using (sqlService)
                {
                    sqlService.Connect();
                    sqlService.Execute();
                }

                // Create MySQL service
                var mysqlService = ParameterizedDatabaseServiceFactory.Create("mysql", config);
                using (mysqlService)
                {
                    mysqlService.Connect();
                    mysqlService.Execute();
                }

                Console.WriteLine($"\n✓ Registered database types: {string.Join(", ", ParameterizedDatabaseServiceFactory.GetRegisteredTypes())}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        static void DemoAbstractFactory()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ ABSTRACT FACTORY - Theme-based UI Components           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Light Theme Application:");
                Console.ResetColor();
                using (var lightApp = new UIApplication(new LightThemeFactory()))
                {
                    var button = lightApp.CreateButton();
                    button.SetText("Submit");
                    button.Render();
                    
                    var checkbox = lightApp.CreateCheckbox();
                    checkbox.SetLabel("Accept Terms");
                    checkbox.Render();
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Dark Theme Application:");
                Console.ResetColor();
                using (var darkApp = new UIApplication(new DarkThemeFactory()))
                {
                    var button = darkApp.CreateButton();
                    button.SetText("OK");
                    button.Render();
                    
                    var checkbox = darkApp.CreateCheckbox();
                    checkbox.SetLabel("Enable Notifications");
                    checkbox.IsChecked = true;
                    checkbox.Render();
                }

                Console.WriteLine($"\n✓ Available themes: {string.Join(", ", UIThemeRegistry.GetAvailableThemes())}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        static void DemoBuilder()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ BUILDER PATTERN - Complex Object Construction          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Building a luxury vehicle:");
                Console.ResetColor();
                
                var vehicle = Vehicle.CreateBuilder()
                    .WithMake("Tesla")
                    .WithModel("Model S")
                    .WithEngine("Electric Motor")
                    .WithTransmission("Automatic")
                    .WithColor("Midnight Silver")
                    .WithInterior("Premium Leather")
                    .WithYear(2024)
                    .WithPrice(89990)
                    .WithGPS(true)
                    .WithAWD(true)
                    .Build();

                vehicle.DisplayInfo();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 SQL Query Builder:");
                Console.ResetColor();

                var query = new SqlQueryBuilder()
                    .Select("id", "name", "email")
                    .From("users")
                    .Where("status = 'active'")
                    .Where("created_date > '2024-01-01'")
                    .OrderBy("created_date DESC", "name ASC")
                    .Limit(100)
                    .Build();

                Console.WriteLine("Generated SQL:");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(query);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        static void DemoPrototype()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ PROTOTYPE PATTERN - Cloning & Version Control          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Document Versioning System:");
                Console.ResetColor();

                var doc = new Document
                {
                    Title = "Enterprise Architecture Guide",
                    Content = "Chapter 1: Design Patterns",
                    Author = "John Architect"
                };
                doc.Tags.Add("architecture");
                doc.Tags.Add("guide");

                var history = new ObjectVersionHistory<Document>(doc, "Initial draft");
                
                doc.Content = "Chapter 1: Design Patterns - Comprehensive Overview";
                history.RecordVersion(doc, "Added comprehensive overview");
                
                doc.Content = "Chapter 1: Complete Design Patterns Guide";
                history.RecordVersion(doc, "Finalized content");
                
                history.PrintHistory();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Document Cloning:");
                Console.ResetColor();
                
                var clonedDoc = doc.DeepClone();
                clonedDoc.Title = "Copied: " + clonedDoc.Title;
                
                Console.WriteLine("Original:");
                doc.DisplayInfo();
                Console.WriteLine("\nDeep Clone (independent copy):");
                clonedDoc.DisplayInfo();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        // ==================== STRUCTURAL PATTERNS ====================

        static void DemonstrerStructuralPatterns()
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║           STRUCTURAL PATTERNS                           ║");
                Console.WriteLine("╠════════════════════════════════════════════════════════╣");
                Console.WriteLine("║ 1. Adapter Pattern         (Interface Conversion)       ║");
                Console.WriteLine("║ 2. Proxy Pattern           (Access Control & Caching) ║");
                Console.WriteLine("║ 3. Other Patterns (Demo)   (Bridge, Composite, etc)   ║");
                Console.WriteLine("║ 4. Back to Main Menu                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.Write("Select a pattern: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DemoAdapter();
                        break;
                    case "2":
                        DemoProxy();
                        break;
                    case "3":
                        Console.WriteLine("\n(Structural patterns: Bridge, Composite, Decorator, Facade, Flyweight)");
                        Console.WriteLine("See source code for full implementations.");
                        PauseForUser();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void DemoAdapter()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ ADAPTER PATTERN - Payment Gateway Integration           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                var gateway = new PaymentGateway();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Registering payment processors:");
                Console.ResetColor();
                
                gateway.RegisterProcessor("PayPal", new PayPalAdapter());
                gateway.RegisterProcessor("Stripe", new StripeAdapter());

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Processing payments through different processors:");
                Console.ResetColor();

                var paypalAmount = gateway.ProcessPayment("PayPal", 150.00m, "USD", "Order #12345");
                Console.WriteLine($"  PayPal processed: ${paypalAmount}");

                var stripeAmount = gateway.ProcessPayment("Stripe", 99.99m, "USD", "Order #12346");
                Console.WriteLine($"  Stripe processed: ${stripeAmount}");

                Console.WriteLine($"\n✓ Available payment processors: {string.Join(", ", gateway.GetAvailableProcessors())}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        static void DemoProxy()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ PROXY PATTERN - Virtual & Caching Proxies               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Virtual Proxy - Lazy Image Loading:");
                Console.ResetColor();

                var imageProxy1 = new ImageProxy("photo1.jpg");
                var imageProxy2 = new ImageProxy("photo2.jpg");
                Console.WriteLine("(Images not loaded yet - proxy created)");
                
                Console.WriteLine("\nCalling Display() on first image:");
                imageProxy1.Display();
                
                Console.WriteLine("\nCalling Display() on second image:");
                imageProxy2.Display();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Caching Proxy - Query Result Caching:");
                Console.ResetColor();

                var dataService = new CachingDataServiceProxy(TimeSpan.FromSeconds(5));
                
                Console.WriteLine("First call (cache miss):");
                var result1 = dataService.GetData("UserProfile:123");
                
                Console.WriteLine("\nSecond call (cache hit):");
                var result2 = dataService.GetData("UserProfile:123");
                
                Console.WriteLine($"\nCache size: {dataService.GetCacheSize()} items");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        // ==================== BEHAVIORAL PATTERNS ====================

        static void DemonstrerBehavioralPatterns()
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║          BEHAVIORAL PATTERNS                            ║");
                Console.WriteLine("╠════════════════════════════════════════════════════════╣");
                Console.WriteLine("║ 1. Observer Pattern        (Pub-Sub Events)            ║");
                Console.WriteLine("║ 2. Command Pattern         (Undo/Redo Stack)          ║");
                Console.WriteLine("║ 3. Other Patterns (Demo)   (Chain, Interpreter, etc)  ║");
                Console.WriteLine("║ 4. Back to Main Menu                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.Write("Select a pattern: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DemoObserver();
                        break;
                    case "2":
                        DemoCommand();
                        break;
                    case "3":
                        Console.WriteLine("\n(Behavioral patterns: Chain of Responsibility, Interpreter, Iterator, etc)");
                        Console.WriteLine("See source code for full implementations.");
                        PauseForUser();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void DemoObserver()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ OBSERVER PATTERN - Real-time Stock Market Updates      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                var stockMarket = new StockMarket();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Registering observers:");
                Console.ResetColor();

                var portfolio = new PortfolioTracker("John's Portfolio");
                portfolio.AddStock("MSFT", 100, 350.00m);
                portfolio.AddStock("AAPL", 50, 180.00m);
                stockMarket.Subscribe(portfolio);

                var analyzer = new MarketAnalyzer();
                stockMarket.Subscribe(analyzer);

                var alerts = new AlertNotifier();
                alerts.SetAlert("MSFT", 400.00m, 300.00m);
                alerts.SetAlert("AAPL", 200.00m, 150.00m);
                stockMarket.Subscribe(alerts);

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Updating stock prices (all observers notified):");
                Console.ResetColor();

                stockMarket.UpdateStockPrice("MSFT", 380.00m);
                stockMarket.UpdateStockPrice("AAPL", 195.00m);
                stockMarket.UpdateStockPrice("MSFT", 405.00m); // Triggers alert
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        static void DemoCommand()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ COMMAND PATTERN - Text Document with Undo/Redo        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            try
            {
                var document = new TextDocument();
                var invoker = new CommandInvoker();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Executing commands on document:");
                Console.ResetColor();

                invoker.Execute(new AppendTextCommand(document, "Hello "));
                invoker.Execute(new AppendTextCommand(document, "Enterprise "));
                invoker.Execute(new AppendTextCommand(document, "Design "));
                invoker.Execute(new AppendTextCommand(document, "Patterns!"));

                Console.WriteLine($"\nDocument content: \"{document.GetContent()}\"");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Performing undo operations:");
                Console.ResetColor();

                invoker.Undo();
                invoker.Undo();
                Console.WriteLine($"After 2 undos: \"{document.GetContent()}\"");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n📌 Performing redo operations:");
                Console.ResetColor();

                invoker.Redo();
                Console.WriteLine($"After 1 redo: \"{document.GetContent()}\"");

                invoker.GetHistory().PrintHistory();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Error: {ex.Message}");
                Console.ResetColor();
            }

            PauseForUser();
        }

        // ==================== UTILITY METHODS ====================

        static void PauseForUser()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
