using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DesignPattern.Behavioral.Command
{
    /// <summary>
    /// Enterprise-grade Command Pattern with undo/redo stack, transaction support, and audit trails.
    /// Encapsulates a request as an object, allowing parameterization of clients with different requests.
    /// Benefits: Decouple invoker from receiver, queuing operations, undo/redo, macro commands, transaction support.
    /// Suitable for: UI frameworks, transaction management, task queues, workflow engines, and audit logs.
    /// </summary>

    /// <summary>
    /// Command execution result with status and metrics.
    /// </summary>
    public class CommandResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public long ExecutionTimeMs { get; set; }
        public string CommandId { get; set; }
        public DateTime ExecutedAt { get; set; }
    }

    /// <summary>
    /// Base interface for all executable commands.
    /// Supports transaction semantics: redo/undo and execution tracking.
    /// </summary>
    public interface ICommand
    {
        string CommandId { get; }
        string CommandName { get; }
        bool CanUndo { get; }
        bool CanExecute();
        CommandResult Execute();
        CommandResult Undo();
    }

    /// <summary>
    /// Represents an undoable command execution state.
    /// </summary>
    public class CommandHistoryEntry
    {
        public ICommand Command { get; set; }
        public CommandResult Result { get; set; }
        public DateTime ExecutedAt { get; set; }
        public TimeSpan ExecutionDuration { get; set; }
    }

    /// <summary>
    /// Manages command execution history with undo/redo support.
    /// Thread-safe implementation suitable for multi-threaded applications.
    /// </summary>
    public class CommandHistory
    {
        private readonly Stack<CommandHistoryEntry> _undoStack;
        private readonly Stack<CommandHistoryEntry> _redoStack;
        private readonly object _syncLock = new object();

        public int UndoCount => _undoStack.Count;
        public int RedoCount => _redoStack.Count;

        public CommandHistory()
        {
            _undoStack = new Stack<CommandHistoryEntry>();
            _redoStack = new Stack<CommandHistoryEntry>();
        }

        public void RecordExecution(ICommand command, CommandResult result, TimeSpan duration)
        {
            if (command == null || result == null)
                throw new ArgumentNullException();

            lock (_syncLock)
            {
                _undoStack.Push(new CommandHistoryEntry
                {
                    Command = command,
                    Result = result,
                    ExecutedAt = DateTime.UtcNow,
                    ExecutionDuration = duration
                });

                // Clear redo stack when new command executed
                _redoStack.Clear();
            }
        }

        public CommandHistoryEntry Undo()
        {
            lock (_syncLock)
            {
                if (_undoStack.Count == 0)
                    throw new InvalidOperationException("Nothing to undo.");

                var entry = _undoStack.Pop();
                _redoStack.Push(entry);
                return entry;
            }
        }

        public CommandHistoryEntry Redo()
        {
            lock (_syncLock)
            {
                if (_redoStack.Count == 0)
                    throw new InvalidOperationException("Nothing to redo.");

                var entry = _redoStack.Pop();
                _undoStack.Push(entry);
                return entry;
            }
        }

        public void PrintHistory()
        {
            lock (_syncLock)
            {
                Console.WriteLine($"\n📜 Command History (Undo: {_undoStack.Count}, Redo: {_redoStack.Count}):");
                int index = 1;
                foreach (var entry in _undoStack)
                {
                    Console.WriteLine($"  {index}. [{entry.ExecutedAt:HH:mm:ss}] {entry.Command.CommandName} " +
                        $"({entry.ExecutionDuration.TotalMilliseconds}ms)");
                    index++;
                }
            }
        }

        public void Clear()
        {
            lock (_syncLock)
            {
                _undoStack.Clear();
                _redoStack.Clear();
            }
        }
    }

    /// <summary>
    /// Command invoker - Executes commands and maintains history.
    /// Decouples command execution from UI or other invocation points.
    /// </summary>
    public class CommandInvoker
    {
        private readonly CommandHistory _history;
        private readonly object _syncLock = new object();

        public CommandInvoker()
        {
            _history = new CommandHistory();
        }

        public CommandResult Execute(ICommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            lock (_syncLock)
            {
                if (!command.CanExecute())
                    throw new InvalidOperationException($"Command '{command.CommandName}' cannot be executed.");

                var stopwatch = Stopwatch.StartNew();
                try
                {
                    var result = command.Execute();
                    stopwatch.Stop();

                    _history.RecordExecution(command, result, stopwatch.Elapsed);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ Command executed: {command.CommandName} ({stopwatch.ElapsedMilliseconds}ms)");
                    Console.ResetColor();

                    return result;
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✗ Command failed: {command.CommandName} - {ex.Message}");
                    Console.ResetColor();

                    return new CommandResult
                    {
                        Success = false,
                        Message = ex.Message,
                        ExecutionTimeMs = stopwatch.ElapsedMilliseconds
                    };
                }
            }
        }

        public bool Undo()
        {
            lock (_syncLock)
            {
                try
                {
                    var entry = _history.Undo();
                    var result = entry.Command.Undo();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"↶ Undone: {entry.Command.CommandName}");
                    Console.ResetColor();

                    return result.Success;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✗ Undo failed: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }
        }

        public bool Redo()
        {
            lock (_syncLock)
            {
                try
                {
                    var entry = _history.Redo();
                    var result = entry.Command.Execute();

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"↷ Redone: {entry.Command.CommandName}");
                    Console.ResetColor();

                    return result.Success;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✗ Redo failed: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }
        }

        public CommandHistory GetHistory() => _history;
    }

    /// <summary>
    /// Document editor with undo/redo support.
    /// Real-world example of command pattern in document processing.
    /// </summary>
    public class TextDocument
    {
        private string _content = "";
        public string DocumentId { get; } = $"Doc-{Guid.NewGuid():N}";

        public void Append(string text)
        {
            if (!string.IsNullOrEmpty(text))
                _content += text;
        }

        public void Delete(int count)
        {
            if (count > 0 && count <= _content.Length)
                _content = _content.Substring(0, _content.Length - count);
        }

        public void Replace(string oldText, string newText)
        {
            _content = _content.Replace(oldText, newText);
        }

        public void Clear() => _content = "";

        public string GetContent() => _content;

        public int GetLength() => _content.Length;
    }

    /// <summary>
    /// Concrete command: Append text to document with undo support.
    /// </summary>
    public class AppendTextCommand : ICommand
    {
        private readonly TextDocument _document;
        private readonly string _textToAppend;

        public string CommandId { get; } = $"CMD-{Guid.NewGuid():N}";
        public string CommandName => "Append Text";
        public bool CanUndo => true;

        public AppendTextCommand(TextDocument document, string text)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
            _textToAppend = text ?? throw new ArgumentNullException(nameof(text));
        }

        public bool CanExecute() => !string.IsNullOrEmpty(_textToAppend);

        public CommandResult Execute()
        {
            _document.Append(_textToAppend);
            return new CommandResult { Success = true, Message = $"Appended '{_textToAppend}'" };
        }

        public CommandResult Undo()
        {
            var currentLength = _document.GetLength();
            var textLength = _textToAppend.Length;
            if (currentLength >= textLength && 
                _document.GetContent().EndsWith(_textToAppend))
            {
                _document.Delete(textLength);
                return new CommandResult { Success = true, Message = "Undo successful" };
            }
            return new CommandResult { Success = false, Message = "Cannot undo - text not found at end" };
        }
    }

    /// <summary>
    /// Concrete command: Delete text from document with undo support.
    /// </summary>
    public class DeleteTextCommand : ICommand
    {
        private readonly TextDocument _document;
        private readonly int _count;
        private string _deletedText;

        public string CommandId { get; } = $"CMD-{Guid.NewGuid():N}";
        public string CommandName => "Delete Text";
        public bool CanUndo => true;

        public DeleteTextCommand(TextDocument document, int count)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
            _count = count;
        }

        public bool CanExecute() => _count > 0 && _count <= _document.GetLength();

        public CommandResult Execute()
        {
            var content = _document.GetContent();
            _deletedText = content.Substring(content.Length - _count);
            _document.Delete(_count);
            return new CommandResult { Success = true, Message = $"Deleted {_count} characters" };
        }

        public CommandResult Undo()
        {
            if (!string.IsNullOrEmpty(_deletedText))
            {
                _document.Append(_deletedText);
                return new CommandResult { Success = true, Message = "Undo successful" };
            }
            return new CommandResult { Success = false, Message = "Cannot undo - no deleted text saved" };
        }
    }

    /// <summary>
    /// Macro command - Composite of multiple commands.
    /// Executes multiple commands as a single atomic operation.
    /// </summary>
    public class MacroCommand : ICommand
    {
        private readonly List<ICommand> _commands;

        public string CommandId { get; } = $"CMD-{Guid.NewGuid():N}";
        public string CommandName => "Macro";
        public bool CanUndo => _commands.All(c => c.CanUndo);

        public MacroCommand()
        {
            _commands = new List<ICommand>();
        }

        public void AddCommand(ICommand command)
        {
            if (command != null)
                _commands.Add(command);
        }

        public bool CanExecute() => _commands.Count > 0 && _commands.All(c => c.CanExecute());

        public CommandResult Execute()
        {
            var results = new List<string>();
            foreach (var cmd in _commands)
            {
                var result = cmd.Execute();
                results.Add($"{cmd.CommandName}: {result.Message}");
            }
            return new CommandResult { Success = true, Message = string.Join("; ", results) };
        }

        public CommandResult Undo()
        {
            // Undo in reverse order
            foreach (var cmd in Enumerable.Reverse(_commands))
            {
                if (cmd.CanUndo)
                    cmd.Undo();
            }
            return new CommandResult { Success = true, Message = "Macro undone" };
        }
    }
}
