using System;
using System.Diagnostics;
using System.Collections.Generic;

#if UNITY_6000_5_OR_NEWER
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
public static class ResetStaticsRegistry
{
#if UNITY_EDITOR
    private static readonly HashSet<Type> REGISTERED_TYPES = new HashSet<Type>();
#endif

    [Conditional("UNITY_EDITOR")]
    public static void Register(Type type)
    {
#if UNITY_EDITOR
        if (type == null) throw new ArgumentNullException(nameof(type));
        if (type.ContainsGenericParameters)
        {
            throw new ArgumentException("Only closed types can be registered.", nameof(type));
        }

        lock (REGISTERED_TYPES)
        {
            REGISTERED_TYPES.Add(type);
        }
#endif
    }

#if UNITY_EDITOR
    internal static Type[] GetRegisteredTypes()
    {
        lock (REGISTERED_TYPES)
        {
            Type[] types = new Type[REGISTERED_TYPES.Count];
            REGISTERED_TYPES.CopyTo(types);
            return types;
        }
    }
#endif
}
