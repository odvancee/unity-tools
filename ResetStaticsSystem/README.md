## ResetStaticsSystem

### Concept

An editor-only centralized utility that resets static fields on both entering and exiting Play Mode. Especially useful with domain reload disabled.

For [Unity 6.5+](https://discussions.unity.com/t/path-to-coreclr-2026-upgrade-guide/1714279#p-7279285-code-reload-12), prefer the built-in [AutoStaticsCleanup](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Unity.Scripting.LifecycleManagement.AutoStaticsCleanupAttribute.html) attribute for static state reset. This utility remains available for manual resets.

### Features

- Reset occurs on entering and exiting Play Mode, preventing static state from leaking in both directions[^1].
- An explicit[^2] custom `[ResetStatics]` attribute.

[^1]: [`SubsystemRegistration`](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/RuntimeInitializeLoadType.SubsystemRegistration.html) reset methods run only on entering Play Mode, allowing runtime static state leaks into Editor.
[^2]: [`SubsystemRegistration`](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/RuntimeInitializeLoadType.SubsystemRegistration.html) methods are too general to indicate static state reset intention.

### Usage

If your scripts use a custom .asmdef, add ResetStaticsSystem to its Assembly Definition References to use `[ResetStatics]` or `ResetStaticsRegistry`. Scripts in Unity's default assemblies need no additional setup.

1. Mark a parameterless, non-generic `static void` method with `[ResetStatics]`.
2. Assign your static fields the same value they have in their initializers.

```csharp
public class Normal
{
    public static int Counter = 0;
    public static event Action Changed;

    [ResetStatics]
    private static void ResetStatics()
    {
        Counter = 0;
        Changed = null;
    }
}
```

A generic class must register itself in its static constructor so the system can find its reset method:

```csharp
public class Generic<T>
{
    public static int Counter = 0;
    public static event Action Changed;

    static Generic()
    {
        // Derived classes need no additional registration
        ResetStaticsRegistry.Register(typeof(Generic<T>));
    }

    [ResetStatics]
    private static void ResetStatics()
    {
        Counter = 0;
        Changed = null;
    }
}
```

### Limitations

- You must manually reset fields to their initial values inside the reset method.
- You must assign the same value both in the field initializer and inside the reset method, because the reset method's assignment overrides the initializer at runtime.

```csharp
public static int Counter = 0; // Lost

[ResetStatics]
private static void ResetStatics() => Counter = 1; // Runtime: 1
```

- Generic classes require static constructor registration boilerplate.