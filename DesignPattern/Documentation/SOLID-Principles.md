# SOLID Principles

[Getting Started](Getting-Started.md) · [Documentation Hub](README.md) · [Creational Patterns](Creational-Patterns.md)

## On this page

- [Single Responsibility](#1-single-responsibility-principle-srp)
- [Open/Closed](#2-openclosed-principle-ocp)
- [Liskov Substitution](#3-liskov-substitution-principle-lsp)
- [Interface Segmentation](#4-interface-segmentation-principle-isp)
- [Dependency Inversion](#5-dependency-inversion-principle-dip)
- [SOLID review checklist](#solid-review-checklist)

---

## 1. Single Responsibility Principle (SRP)

```mermaid
flowchart LR
  Invoice[Invoice Data] --> Calc[InvoiceCalculator]
  Calc --> Format[InvoiceFormatter]
  Format --> Repo[InvoiceRepository]
```

**Rule:** A class should have one reason to change.

**Real-world example:** An invoice service separates calculation, PDF formatting, and database storage.

Avoid combining unrelated responsibilities such as calculation, formatting, and persistence in one class.

### Repository examples

- `Invoice` — invoice data
- `InvoiceCalculator` — calculation
- `InvoiceFormatter` — display format
- `InvoiceRepository` — persistence

### Beginner guidance

Ask: **"What is this class responsible for?"** If the answer contains several unrelated jobs, consider separate classes.

## 2. Open/Closed Principle (OCP)

```mermaid
flowchart LR
  Calc[DiscountCalculator] --> Policy[IDiscountPolicy]
  Policy --> Regular[Regular]
  Policy --> Premium[Premium]
  Policy --> Seasonal[Seasonal]
```

**Rule:** Software entities should be open for extension and closed for modification.

**Real-world example:** An e-commerce checkout adds a loyalty discount without changing the checkout engine.

The discount calculator receives an `IDiscountPolicy`. New discounts can be added through new policy classes instead of changing existing discount logic.

### Repository examples

- `IDiscountPolicy`
- `RegularDiscount`
- `PremiumDiscount`
- `SeasonalDiscount`
- `DiscountCalculator`

### Beginner guidance

Prefer a new implementation over an ever-growing chain of `if` or `switch` statements.

## 3. Liskov Substitution Principle (LSP)

```mermaid
flowchart LR
  Client[MoveBird] --> Bird[Bird Abstraction]
  Bird --> Flying[FlyingBird]
  Bird --> Walking[WalkingBird]
```

**Rule:** A derived type must be safe to use anywhere a base type is expected.

**Real-world example:** Replacing one payment provider with another must keep the payment API behavior predictable.

The examples separate `FlyingBird` and `WalkingBird` by behavior while keeping `Bird.Move()` meaningful for both.

### Repository examples

- `Bird`
- `FlyingBird`
- `WalkingBird`

### Beginner guidance

Do not create inheritance only for code reuse. A subtype must preserve the expected behavior of its base abstraction.

## 4. Interface Segmentation Principle (ISP)

```mermaid
flowchart LR
  Employee[Employee] --> Work[IWorkable]
  Employee --> Eat[IEatable]
  Robot[Robot] --> Work
```

**Rule:** Prefer small, role-specific interfaces.

**Real-world example:** A printer supports printing, while a fax-enabled device adds a separate fax capability.

`IWorkable` and `IEatable` avoid forcing a robot to implement an eating capability.

### Repository examples

- `IWorkable`
- `IEatable`
- `Employee`
- `Robot`

### Beginner guidance

If every implementation must add unrelated empty methods, split the interface.

## 5. Dependency Inversion Principle (DIP)

```mermaid
flowchart LR
  Notification[NotificationService] --> Sender[IMessageSender]
  Sender --> Console[Console Sender]
  Sender -. alternate .-> Email[Email Sender]
```

**Rule:** High-level code should depend on abstractions, not low-level implementations.

**Real-world example:** A notification service can switch from email to SMS by replacing only the injected sender.

`NotificationService` depends on `IMessageSender`. It does not know whether messages are printed, emailed, or sent over a network.

### Repository examples

- `IMessageSender`
- `ConsoleMessageSender`
- `NotificationService`

### Beginner guidance

Pass dependencies into constructors or methods. This makes unit testing and implementation replacement easier.

## SOLID review checklist

- Can one class be described with one responsibility?
- Can behavior be added without editing existing code?
- Is inherited behavior truly substitutable?
- Are interfaces focused and meaningful?
- Do classes depend on abstractions rather than concrete details?
