// MIT License - Copyright (c) odvancee
// Source: https://github.com/odvancee/unity-tools

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

#if UNITY_6000_5_OR_NEWER
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
[InitializeOnLoad]
internal static class ResetStaticsSystem
{
    private static HashSet<Action> _methods;

    static ResetStaticsSystem()
    {
        EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
    }

    private static void HandlePlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.ExitingPlayMode)
        {
            CacheMethods();
            ExecuteResets();
        }
    }

    private static void CacheMethods()
    {
        Type[] registeredTypes = ResetStaticsRegistry.GetRegisteredTypes();
        _methods = new HashSet<Action>();
#if UNITY_6000_5_OR_NEWER
        IReadOnlyList<Assembly> assemblies = UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
#endif

        foreach (Assembly assembly in assemblies)
        {
            string assemblyName = assembly.FullName;

            if (assemblyName.StartsWith("System") ||
                assemblyName.StartsWith("mscorlib") ||
                assemblyName.StartsWith("Mono") ||
                assemblyName.StartsWith("UnityEditor") ||
                assemblyName.StartsWith("UnityEngine"))
            {
                continue;
            }

            IEnumerable<Type> types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                types = e.Types;
            }

            foreach (Type type in types)
            {
                CacheMethod(type);
            }
        }

        foreach (Type type in registeredTypes)
        {
            CacheMethod(type);
        }
    }

    private static void CacheMethod(Type type)
    {
        if (type == null) return;
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        MethodInfo[] methods = type.GetMethods(flags);

        foreach (MethodInfo method in methods)
        {
            if (method.ReturnType != typeof(void)) continue;
            if (method.ContainsGenericParameters) continue;
            if (!method.IsDefined(typeof(ResetStaticsAttribute), false)) continue;
            if (method.GetParameters().Length != 0) continue;

            _methods.Add((Action)Delegate.CreateDelegate(typeof(Action), method));
        }
    }

    private static void ExecuteResets()
    {
        if (_methods == null || _methods.Count == 0) return;

        foreach (Action method in _methods)
        {
            try
            {
                method.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }
}
#endif
