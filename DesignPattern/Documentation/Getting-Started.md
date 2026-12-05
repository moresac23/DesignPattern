# Getting Started

[Documentation Hub](README.md) · [SOLID Principles](SOLID-Principles.md)

## On this page

- [Prerequisites](#prerequisites)
- [Run the solution](#run-the-solution)
- [A beginner's mental model](#a-beginners-mental-model)
- [How to study an example](#how-to-study-an-example)
- [When to use a pattern](#when-to-use-a-pattern)
- [SOLID first](#solid-first)

## Prerequisites

- Visual Studio 2026 or a compatible modern .NET IDE
- .NET 10 SDK
- Windows PowerShell or another terminal

Check the SDK:

```powershell
dotnet --version
```

## Run the solution

From the solution folder:

```powershell
dotnet run --project .\ConsoleTestDesignPattern\ConsoleTestDesignPattern.csproj
```

The console application displays four main areas:

1. Creational patterns
2. Structural patterns
3. Behavioral patterns
4. SOLID principles

## A beginner's mental model

A design pattern is a reusable solution shape for a recurring software problem. It is not a library, framework, or a promise that every application needs it.

For example:

- **Singleton** means one shared instance.
- **Factory** means one place decides which implementation to create.
- **Observer** means subscribers are notified when an event occurs.
- **Strategy** means an algorithm can be selected at runtime.
- **Decorator** means behavior can be layered around an existing object.

## How to study an example

For each pattern:

1. Read the public interface first.
2. Identify the participant that represents the abstraction.
3. Find the concrete implementation.
4. Inspect how the client uses the abstraction.
5. Explain what changes if the implementation changes.

## Example: replace implementation without changing the client

```csharp
IMessageSender sender = new ConsoleMessageSender();
var service = new NotificationService(sender);

await service.NotifyAsync("user@example.com", "Hello");
```

The `NotificationService` depends on `IMessageSender`, not a specific delivery system. A console sender, email sender, or SMS sender can be supplied independently.

## When to use a pattern

Use a pattern when:

- The problem occurs repeatedly.
- The pattern makes a change easier.
- The resulting code is clearer than a direct implementation.
- The team can understand the tradeoff.

Do not introduce a pattern only because it sounds important.

## SOLID first

Before learning patterns, understand [SOLID Principles](SOLID-Principles.md). SOLID helps prevent patterns from becoming complicated abstractions that do not solve real problems.

---

[Documentation hub](README.md) · [Next: SOLID Principles](SOLID-Principles.md)
