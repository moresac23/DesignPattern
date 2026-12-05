# Structural Patterns

[Creational Patterns](Creational-Patterns.md) · [Documentation Hub](README.md) · [Behavioral Patterns](Behavioral-Patterns.md)

## On this page

- [Adapter](#adapter)
- [Bridge](#bridge)
- [Composite](#composite)
- [Decorator](#decorator)
- [Facade](#facade)
- [Flyweight](#flyweight)
- [Proxy](#proxy)
- [Beginner selection guide](#beginner-selection-guide)

---

## Adapter

```mermaid
flowchart LR
  Client[Client] --> Interface[IExpectedInterface]
  Interface --> Adapter[Adapter]
  Adapter --> Legacy[Legacy API]
```

**Intent:** Convert one interface into another interface expected by a client.

**Real-world example:** An application translates a legacy XML vendor API into a modern JSON interface.

**Source:** `DesignPattern/Structural/Adapter/Adapter.cs`

Use it for legacy APIs, third-party SDKs, and integration boundaries.

## Bridge

```mermaid
flowchart LR
  Abstraction[Shape Abstraction] --> Impl[IRenderer]
  Impl --> Vector[Vector]
  Impl --> Raster[Raster]
```

**Intent:** Separate abstraction from implementation so both can change independently.

**Real-world example:** A drawing application renders the same shape to a screen or printer using different renderers.

**Source:** `DesignPattern/Structural/Bridge/Bridge.cs`

Examples include shapes that may use different renderers.

**Tradeoff:** Adds layers and interfaces but prevents inheritance combinations from multiplying.

## Composite

```mermaid
flowchart LR
  Root[Composite Root] --> Leaf1[Leaf]
  Root --> Group[Composite Group]
  Group --> Leaf2[Leaf]
  Group --> Leaf3[Leaf]
```

**Intent:** Treat individual objects and groups of objects consistently.

**Real-world example:** A file manager totals the size of a folder containing files and nested folders.

**Source:** `DesignPattern/Structural/Composite/Composite.cs`

Typical examples:

- File and folder trees
- Menu and submenu structures
- UI panels and controls

## Decorator

```mermaid
flowchart LR
  Client[Client] --> Decorator1[Trim Decorator]
  Decorator1 --> Decorator2[Prefix Decorator]
  Decorator2 --> Base[Base Operation]
```

**Intent:** Add behavior to an object by wrapping it.

**Real-world example:** A coffee order adds milk, syrup, and extra-shot wrappers while retaining a common drink interface.

**Source:** `DesignPattern/Structural/Decorator/Decorator.cs`

The repository also contains reusable decorator options:

- `TrimmingDecorator`
- `PrefixDecorator`
- TTL cache proxy
- bridge operation wrapper

### Example

```csharp
IComponentOperation operation = new BaseComponentOperation();
operation = new TrimmingDecorator(operation);
operation = new PrefixDecorator(operation, "[demo] ");
```

Decorators are usually added at runtime and remain composable.

## Facade

```mermaid
flowchart LR
  Client[Client] --> Facade[Simple Facade]
  Facade --> Sub1[Subsystem A]
  Facade --> Sub2[Subsystem B]
  Facade --> Sub3[Subsystem C]
```

**Intent:** Provide a simple interface over several complex subsystems.

**Real-world example:** One "place order" operation coordinates inventory, payment, shipping, and confirmation services.

**Source:** `DesignPattern/Structural/Facade/Facade.cs`

A facade reduces the number of concepts a client must know, but it should not hide important error or transaction details.

## Flyweight

```mermaid
flowchart LR
  Factory[Flyweight Factory] --> Shared[Shared State]
  Context1[Context A] --> Shared
  Context2[Context B] --> Shared
```

**Intent:** Share expensive intrinsic state among many objects.

**Real-world example:** A map renders thousands of trees by sharing a few repeated textures and models.

**Source:** `DesignPattern/Structural/Flyweight/Flyweight.cs`

Keep in the shared flyweight:

- Textures
- Fonts
- Shared configuration
- Reusable immutable state

Keep outside it:

- Position
- Identity
- Request-specific state

Use it mainly for large object counts where memory measurements justify the complexity.

## Proxy

```mermaid
flowchart LR
  Client[Client] --> Proxy[Proxy]
  Proxy --> Real[Real Object]
  Proxy -. cache/auth/log .-> Control[Control Policy]
```

**Intent:** Provide a substitute that controls access to another object.

**Real-world example:** A remote file proxy checks authorization and loads an image from storage only when displayed.

**Source:** `DesignPattern/Structural/Proxy/Proxy.cs`

Common proxy types:

- **Virtual proxy** — lazy creation/loading
- **Protection proxy** — authorization
- **Caching proxy** — cached results
- **Logging/profiling proxy** — observation and metrics

## Beginner selection guide

| Requirement | Consider |
|---|---|
| Translate an existing interface | Adapter |
| Separate two independent hierarchies | Bridge |
| Represent nested trees uniformly | Composite |
| Stack optional behavior | Decorator |
| Simplify many subsystems | Facade |
| Share state across many objects | Flyweight |
| Add control around another object | Proxy |
