using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPattern.Creational.AbstractFactory
{
    /// <summary>
    /// Enterprise-grade Abstract Factory Pattern with theme management, logging, and factory registry.
    /// Provides an interface for creating families of related or dependent objects (UI themes, payment providers, etc.).
    /// Benefits: Consistency across families, easy theme switching, simplified testing with mocks.
    /// Suitable for: Multi-theme applications, cross-platform support, plugin architecture, and payment gateway integration.
    /// </summary>

    /// <summary>
    /// Represents a renderable UI component with state management and lifecycle.
    /// </summary>
    public interface IUIComponent
    {
        string ComponentId { get; }
        string Theme { get; }
        void Render();
        void Dispose();
    }

    /// <summary>
    /// Button component interface with event handling.
    /// </summary>
    public interface IButton : IUIComponent
    {
        event EventHandler<ButtonClickedEventArgs> Clicked;
        void Click();
        void SetText(string text);
    }

    /// <summary>
    /// Checkbox component interface with state management.
    /// </summary>
    public interface ICheckbox : IUIComponent
    {
        bool IsChecked { get; set; }
        event EventHandler StateChanged;
        void SetLabel(string label);
    }

    /// <summary>
    /// Factory interface for creating theme-specific UI components.
    /// </summary>
    public interface IUIThemeFactory
    {
        string ThemeName { get; }
        IButton CreateButton();
        ICheckbox CreateCheckbox();
        void ApplyThemeStyles();
    }

    public class ButtonClickedEventArgs : EventArgs
    {
        public string ButtonId { get; set; }
        public DateTime ClickTime { get; set; }
    }

    // ============= LIGHT THEME COMPONENTS =============

    public class LightThemeButton : IButton
    {
        private string _text = "Light Button";
        private bool _disposed;

        public string ComponentId { get; } = $"Button-Light-{Guid.NewGuid():N}";
        public string Theme => "Light";
        public event EventHandler<ButtonClickedEventArgs> Clicked;

        public void Click()
        {
            ThrowIfDisposed();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"[{Theme}] Button '{_text}' clicked");
            Console.ResetColor();
            Clicked?.Invoke(this, new ButtonClickedEventArgs 
            { 
                ButtonId = ComponentId, 
                ClickTime = DateTime.UtcNow 
            });
        }

        public void Render()
        {
            ThrowIfDisposed();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"🔘 [{Theme}] {_text}");
            Console.ResetColor();
        }

        public void SetText(string text)
        {
            ThrowIfDisposed();
            _text = text ?? throw new ArgumentNullException(nameof(text));
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(LightThemeButton));
        }

        public void Dispose()
        {
            _disposed = true;
        }
    }

    public class LightThemeCheckbox : ICheckbox
    {
        private string _label = "Option";
        private bool _isChecked;
        private bool _disposed;

        public string ComponentId { get; } = $"Checkbox-Light-{Guid.NewGuid():N}";
        public string Theme => "Light";
        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                ThrowIfDisposed();
                if (_isChecked != value)
                {
                    _isChecked = value;
                    StateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        public event EventHandler StateChanged;

        public void Render()
        {
            ThrowIfDisposed();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"☐ [{Theme}] {_label} {(_isChecked ? "✓" : "")}");
            Console.ResetColor();
        }

        public void SetLabel(string label)
        {
            ThrowIfDisposed();
            _label = label ?? throw new ArgumentNullException(nameof(label));
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(LightThemeCheckbox));
        }

        public void Dispose()
        {
            _disposed = true;
        }
    }

    // ============= DARK THEME COMPONENTS =============

    public class DarkThemeButton : IButton
    {
        private string _text = "Dark Button";
        private bool _disposed;

        public string ComponentId { get; } = $"Button-Dark-{Guid.NewGuid():N}";
        public string Theme => "Dark";
        public event EventHandler<ButtonClickedEventArgs> Clicked;

        public void Click()
        {
            ThrowIfDisposed();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"[{Theme}] Button '{_text}' clicked");
            Console.ResetColor();
            Clicked?.Invoke(this, new ButtonClickedEventArgs 
            { 
                ButtonId = ComponentId, 
                ClickTime = DateTime.UtcNow 
            });
        }

        public void Render()
        {
            ThrowIfDisposed();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"● [{Theme}] {_text}");
            Console.ResetColor();
        }

        public void SetText(string text)
        {
            ThrowIfDisposed();
            _text = text ?? throw new ArgumentNullException(nameof(text));
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(DarkThemeButton));
        }

        public void Dispose()
        {
            _disposed = true;
        }
    }

    public class DarkThemeCheckbox : ICheckbox
    {
        private string _label = "Option";
        private bool _isChecked;
        private bool _disposed;

        public string ComponentId { get; } = $"Checkbox-Dark-{Guid.NewGuid():N}";
        public string Theme => "Dark";
        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                ThrowIfDisposed();
                if (_isChecked != value)
                {
                    _isChecked = value;
                    StateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        public event EventHandler StateChanged;

        public void Render()
        {
            ThrowIfDisposed();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"■ [{Theme}] {_label} {(_isChecked ? "✓" : "")}");
            Console.ResetColor();
        }

        public void SetLabel(string label)
        {
            ThrowIfDisposed();
            _label = label ?? throw new ArgumentNullException(nameof(label));
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(DarkThemeCheckbox));
        }

        public void Dispose()
        {
            _disposed = true;
        }
    }

    // ============= THEME FACTORIES =============

    public class LightThemeFactory : IUIThemeFactory
    {
        public string ThemeName => "Light";

        public IButton CreateButton()
        {
            return new LightThemeButton();
        }

        public ICheckbox CreateCheckbox()
        {
            return new LightThemeCheckbox();
        }

        public void ApplyThemeStyles()
        {
            Console.WriteLine("📋 Light theme styles applied: Soft grays, subtle borders");
        }
    }

    public class DarkThemeFactory : IUIThemeFactory
    {
        public string ThemeName => "Dark";

        public IButton CreateButton()
        {
            return new DarkThemeButton();
        }

        public ICheckbox CreateCheckbox()
        {
            return new DarkThemeCheckbox();
        }

        public void ApplyThemeStyles()
        {
            Console.WriteLine("🌙 Dark theme styles applied: Dark background, bright accents");
        }
    }

    /// <summary>
    /// Application demonstrating Abstract Factory Pattern with dependency injection.
    /// Encapsulates UI component creation and ensures theme consistency.
    /// </summary>
    public class UIApplication : IDisposable
    {
        private readonly IUIThemeFactory _factory;
        private readonly List<IUIComponent> _components;
        private bool _disposed;

        public string ApplicationId { get; } = $"App-{Guid.NewGuid():N}";
        public string CurrentTheme => _factory.ThemeName;

        public UIApplication(IUIThemeFactory factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _components = new List<IUIComponent>();
        }

        /// <summary>
        /// Creates and manages UI components using the factory.
        /// </summary>
        public IButton CreateButton()
        {
            ThrowIfDisposed();
            var button = _factory.CreateButton();
            _components.Add(button);
            return button;
        }

        public ICheckbox CreateCheckbox()
        {
            ThrowIfDisposed();
            var checkbox = _factory.CreateCheckbox();
            _components.Add(checkbox);
            return checkbox;
        }

        public void Render()
        {
            ThrowIfDisposed();
            Console.WriteLine($"\n=== Application [{CurrentTheme} Theme] ===");
            _factory.ApplyThemeStyles();
            Console.WriteLine("Components:");
            foreach (var component in _components)
            {
                component.Render();
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(UIApplication));
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                foreach (var component in _components)
                {
                    component.Dispose();
                }
                _components.Clear();
                _disposed = true;
            }
        }
    }

    /// <summary>
    /// Theme factory registry for managing multiple theme implementations.
    /// Enables dynamic theme switching and extensibility.
    /// </summary>
    public static class UIThemeRegistry
    {
        private static readonly Dictionary<string, Func<IUIThemeFactory>> _factories = 
            new Dictionary<string, Func<IUIThemeFactory>>(StringComparer.OrdinalIgnoreCase)
            {
                { "Light", () => new LightThemeFactory() },
                { "Dark", () => new DarkThemeFactory() }
            };

        public static void RegisterTheme(string themeName, Func<IUIThemeFactory> factory)
        {
            if (string.IsNullOrWhiteSpace(themeName) || factory == null)
                throw new ArgumentException("Theme name and factory cannot be null.");

            _factories[themeName] = factory;
        }

        public static IUIThemeFactory GetFactory(string themeName)
        {
            if (!_factories.TryGetValue(themeName, out var factory))
                throw new InvalidOperationException($"Theme '{themeName}' not registered.");

            return factory();
        }

        public static IEnumerable<string> GetAvailableThemes() => _factories.Keys.OrderBy(x => x);
    }
}
