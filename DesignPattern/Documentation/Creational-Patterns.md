# Creational Patterns

[SOLID Principles](SOLID-Principles.md) · [Documentation Hub](README.md) · [Structural Patterns](Structural-Patterns.md)

## On this page

- [Singleton](#singleton)
- [Factory Method](#factory-method)
- [Abstract Factory](#abstract-factory)
- [Builder](#builder)
- [Prototype](#prototype)
- [Beginner selection guide](#beginner-selection-guide)

---

## Singleton

```mermaid
flowchart LR
  Client1[Client A] --> Instance[Singleton Instance]
  Client2[Client B] --> Instance
  Instance --> State[Shared State]
```

**Intent:** Ensure a class has one shared instance and a global access point.

**Real-world example:** A database configuration manager shares one validated configuration across application modules.

**Source:** `DesignPattern/Creational/Singleton/Singleton.cs`

### Implementation choices

- **Lazy Singleton** — creates the instance only when it is first needed.
- **Static Constructor Singleton** — initialization is guaranteed once by the CLR.
- **Double-Checked Locking** — compatibility-oriented locking implementation.
- **Configurable Lazy Singleton** — demonstrates different `LazyThreadSafetyMode` choices.

### Example

```csharp
var first = LazySingleton.Instance;
var second = LazySingleton.Instance;

Console.WriteLine(ReferenceEquals(first, second));
```

### Use carefully

Singletons can introduce hidden shared state and make tests harder. Prefer dependency injection for services when a singleton is not an actual lifecycle requirement.

## Factory Method

```mermaid
flowchart LR
  Client[Client] --> Factory[Factory Method]
  Factory --> Sql[SQL Service]
  Factory --> Mysql[MySQL Service]
```

**Intent:** Let a subclass or factory decide which concrete object to create.

**Real-world example:** A payment module creates Stripe or PayPal objects based on the selected provider.

**Source:** `DesignPattern/Creational/FactoryMethod/FactoryMethod.cs`

### When to use

- The exact implementation depends on configuration or input.
- The client should not know concrete implementation types.
- New implementations should be easy to register.

## Abstract Factory

```mermaid
flowchart LR
  App[UIApplication] --> Theme[IUIThemeFactory]
  Theme --> Light[Light Family]
  Theme --> Dark[Dark Family]
  Light --> LightButton[Button + Checkbox]
  Dark --> DarkButton[Button + Checkbox]
```

**Intent:** Create compatible families of objects.

**Real-world example:** A UI framework provides matching light-theme or dark-theme buttons and dialogs.

**Source:** `DesignPattern/Creational/AbstractFactory/AbstractFactory.cs`

Example families:

- Light theme: light button and light checkbox
- Dark theme: dark button and dark checkbox

The application receives `IUIThemeFactory`, so it does not construct each theme component directly.

## Builder

```mermaid
flowchart LR
  Director[Client/Director] --> Builder[Builder Steps]
  Builder --> Step1[Configure]
  Step1 --> Step2[Validate]
  Step2 --> Product[Final Product]
```

**Intent:** Construct complex objects step by step.

**Real-world example:** A travel booking site builds a flight reservation with passenger, baggage, seat, and insurance options.

**Source:** `DesignPattern/Creational/Builder/Builder.cs`

Useful for:

- Readable object configuration
- Optional construction values
- Validation at the final `Build()` step
- Different representations assembled from the same process

## Prototype

```mermaid
flowchart LR
  Registry[Prototype Registry] --> Source[Prototype Object]
  Source --> Shallow[Shallow Copy]
  Source --> Deep[Deep Copy]
  Shallow --> Result1[Variant]
  Deep --> Result2[Independent Variant]
```

**Intent:** Create a copy from an existing object.

**Real-world example:** A document editor duplicates an existing formatted proposal before editing it.

**Source:** `DesignPattern/Creational/Prototype/Prototype.cs`

### Basic options

- **Shallow copy** — copies references instead of nested object state.
- **Deep copy** — creates independent copies of nested state.
- **Registry** — stores named prototype objects.
- **Version history** — preserves earlier copies.

A deep copy is safer when callers may mutate nested collections or objects.

## Beginner selection guide

| Requirement | Consider |
|---|---|
| Exactly one shared instance | Singleton |
| One implementation selected from alternatives | Factory Method |
| Multiple compatible component families | Abstract Factory |
| Many optional construction steps | Builder |
| Copy an existing configured object | Prototype |
