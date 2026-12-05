# Design Pattern Library Documentation

This documentation explains the design-pattern examples in this repository for beginners and also describes the production-oriented variations used by experienced developers.

## Start here

1. [Getting Started](Getting-Started.md)
2. [SOLID Principles](SOLID-Principles.md)
3. [Creational Patterns](Creational-Patterns.md)
4. [Structural Patterns](Structural-Patterns.md)
5. [Behavioral Patterns](Behavioral-Patterns.md)

## Recommended learning path

### 1. Learn the SOLID principles

SOLID is the foundation for maintainable object-oriented design:

- **S** — A class should have one reason to change.
- **O** — Software should be open for extension but closed for modification.
- **L** — A subtype must remain usable wherever its base type is required.
- **I** — Prefer small, focused interfaces over large interfaces.
- **D** — Depend on abstractions rather than concrete implementations.

### 2. Learn by category

- **Creational patterns** control object creation.
- **Structural patterns** control composition and relationships between objects.
- **Behavioral patterns** control communication and responsibility between objects.

### 3. Run the console examples

```powershell
dotnet run --project .\ConsoleTestDesignPattern\ConsoleTestDesignPattern.csproj
```

Use the console menu to compare implementations and observe the same pattern in different scenarios.

## Solution architecture

```mermaid
flowchart LR
  Client[Console Demo] --> Creational[Creational Patterns]
  Client --> Structural[Structural Patterns]
  Client --> Behavioral[Behavioral Patterns]
  Client --> Solid[SOLID Principles]
  Creational --> Create[Created Objects]
  Structural --> Compose[Composed Objects]
  Behavioral --> Coordinate[Coordinated Objects]
  Solid --> Quality[Maintainable Abstractions]
```

## Source layout

```text
DesignPattern/
├── Creational/
├── Structural/
├── Behavioral/
└── SOLID/
ConsoleTestDesignPattern/
└── Program.cs
Documentation/
├── README.md
├── Getting-Started.md
├── SOLID-Principles.md
├── Creational-Patterns.md
├── Structural-Patterns.md
└── Behavioral-Patterns.md
```

## Documentation map

| Guide | Focus |
|---|---|
| [Getting Started](Getting-Started.md) | Prerequisites, running the solution, and a study method |
| [SOLID Principles](SOLID-Principles.md) | Five maintainability principles |
| [Creational Patterns](Creational-Patterns.md) | Singleton, Factory Method, Abstract Factory, Builder, and Prototype |
| [Structural Patterns](Structural-Patterns.md) | Adapter through Proxy |
| [Behavioral Patterns](Behavioral-Patterns.md) | Chain of Responsibility through Visitor |

## Quick navigation

- [Repository overview](../../README.md)
- [Getting Started](Getting-Started.md)
- [SOLID Principles](SOLID-Principles.md)
- [Creational Patterns](Creational-Patterns.md)
- [Structural Patterns](Structural-Patterns.md)
- [Behavioral Patterns](Behavioral-Patterns.md)
- [Historical archive](Archive/README.md)