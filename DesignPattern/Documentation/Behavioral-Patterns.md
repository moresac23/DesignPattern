# Behavioral Patterns

[Structural Patterns](Structural-Patterns.md) · [Documentation Hub](README.md)

## On this page

- [Chain of Responsibility](#chain-of-responsibility)
- [Command](#command)
- [Interpreter](#interpreter)
- [Iterator](#iterator)
- [Mediator](#mediator)
- [Memento](#memento)
- [Observer](#observer)
- [State](#state)
- [Strategy](#strategy)
- [Template Method](#template-method)
- [Visitor](#visitor)
- [Beginner selection guide](#beginner-selection-guide)

---

## Chain of Responsibility

```mermaid
flowchart LR
  Request[Request] --> H1[Handler 1]
  H1 -->|Next| H2[Handler 2]
  H2 -->|Next| H3[Handler 3]
```

**Intent:** Pass a request through a chain until one handler completes it.

**Real-world example:** A support request passes through security, technical, and billing validation handlers.

**Source:** `DesignPattern/Behavioral/ChainOfResponsibility/ChainOfResponsibility.cs`

Use for validation pipelines, approval levels, logging severity, and middleware.

## Command

```mermaid
flowchart LR
  Invoker[Invoker] --> Command[Command]
  Command --> Receiver[Receiver]
  Command --> History[Undo History]
```

**Intent:** Represent a request as an object.

**Real-world example:** A text editor stores cut, paste, and formatting actions so users can undo or redo them.

**Source:** `DesignPattern/Behavioral/Command/Command.cs`

Benefits include queued operations, undo/redo history, logging, and retry handling.

## Interpreter

```mermaid
flowchart LR
  Expression[Expression Text] --> Parser[Interpreter]
  Parser --> Context[Context]
  Context --> Result[Result]
```

**Intent:** Represent a grammar and interpret expressions.

**Real-world example:** An application evaluates a small rule language such as `age >= 18 AND country = US`.

**Source:** `DesignPattern/Behavioral/Interpreter/Interpreter.cs`

Use only for small domain languages. A parser framework or expression engine may be more appropriate for complex syntax.

## Iterator

```mermaid
flowchart LR
  Client[Client] --> Iterator[Iterator]
  Iterator --> Collection[Collection]
  Iterator --> Next[Next Element]
```

**Intent:** Traverse elements without exposing the collection's internal structure.

**Real-world example:** A reporting engine visits each page of an invoice collection in sequence.

**Source:** `DesignPattern/Behavioral/Iterator/Iterator.cs`

Modern C# often uses `IEnumerable<T>` or `IAsyncEnumerable<T>` instead of a custom iterator class.

## Mediator

```mermaid
flowchart LR
  A[Component A] --> Mediator[Mediator]
  B[Component B] --> Mediator
  Mediator --> C[Component C]
  Mediator --> D[Component D]
```

**Intent:** Centralize communication among cooperating objects.

**Real-world example:** A chat room routes each participant's message without participants addressing every peer directly.

**Source:** `DesignPattern/Behavioral/Mediator/Mediator.cs`

A mediator can reduce direct dependencies but should not become an all-purpose service locator.

## Memento

```mermaid
flowchart LR
  Originator[Originator] -->|Create| Memento[Memento]
  Caretaker[Caretaker] --> Memento
  Caretaker -->|Restore| Originator
```

**Intent:** Capture and restore state without exposing implementation details.

**Real-world example:** A game saves a checkpoint and restores the player's position and inventory later.

**Source:** `DesignPattern/Behavioral/Memento/Memento.cs`

Useful for undo, checkpoints, and snapshot/restore workflows.

## Observer

```mermaid
flowchart LR
  Subject[Subject] --> Observer1[Observer A]
  Subject --> Observer2[Observer B]
  Subject --> Observer3[Observer C]
```

**Intent:** Notify interested objects when state or events change.

**Real-world example:** A stock-price update notifies dashboards, alerts, and audit logs subscribed to that symbol.

**Source:** `DesignPattern/Behavioral/Observer/Observer.cs`

Advanced concerns include:

- Subscription lifetime
- Thread safety
- Slow subscribers
- Cancellation
- Delivery failure

## State

```mermaid
flowchart LR
  Context[Context] --> State1[State A]
  State1 -->|Transition| State2[State B]
  State2 -->|Transition| State3[State C]
```

**Intent:** Make an object's behavior depend on its current state.

**Real-world example:** An order behaves as draft, paid, shipped, or canceled as its state machine transitions.

**Source:** `DesignPattern/Behavioral/State/State.cs`

This often replaces large conditional blocks and makes invalid state transitions explicit.

## Strategy

```mermaid
flowchart LR
  Context[Strategy Context] --> Interface[IStrategy]
  Interface --> StrategyA[Algorithm A]
  Interface --> StrategyB[Algorithm B]
```

**Intent:** Select an algorithm independently from the client.

**Real-world example:** A navigation app switches among fastest-route, shortest-route, and fuel-saving strategies.

**Source:** `DesignPattern/Behavioral/Strategy/Strategy.cs`

The repository also provides async, cancellable strategy examples in `BehavioralOptions.cs`.

```csharp
var context = new StrategyContext<string, string>(new TransformStrategy());
var result = await context.ExecuteAsync("hello");
```

## Template Method

```mermaid
flowchart LR
  Base[Template Algorithm] --> Fixed[Fixed Step]
  Fixed --> Hook[Overridden Hook]
  Hook --> Finish[Fixed Finish]
```

**Intent:** Define an algorithm skeleton and let subclasses replace selected steps.

**Real-world example:** CSV, XML, and JSON report exporters follow the same load, transform, and save workflow.

**Source:** `DesignPattern/Behavioral/TemplateMethod/TemplateMethod.cs`

Use composition or dependency injection when different behaviors are more naturally supplied externally.

## Visitor

```mermaid
flowchart LR
  Structure[Element Structure] --> Visitor[IVisitor]
  Visitor --> ElementA[Element A]
  Visitor --> ElementB[Element B]
```

**Intent:** Add operations to a stable object structure without changing its element classes.

**Real-world example:** A document exports paragraphs, images, and tables to PDF or HTML through separate visitors.

**Source:** `DesignPattern/Behavioral/Visitor/Visitor.cs`

Useful for export, validation, and reporting across a family of related element types.

## Beginner selection guide

| Requirement | Consider |
|---|---|
| Sequential request handling | Chain of Responsibility |
| Queue or undo operations | Command |
| Evaluate an expression language | Interpreter |
| Traverse a collection | Iterator |
| Centralize object communication | Mediator |
| Save and restore state | Memento |
| Publish events | Observer |
| Change behavior with state | State |
| Select an algorithm | Strategy |
| Fix an algorithm skeleton | Template Method |
| Add operations across element types | Visitor |
