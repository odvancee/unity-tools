// MIT License - Copyright (c) odvancee
// Source: https://github.com/odvancee/unity-tools

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

public class EditorWindowUtility
{
    [Shortcut("Window/Close Tab", KeyCode.W, ShortcutModifiers.Control)]
    private static void CloseTab(ShortcutArguments args)
    {
        EditorWindow window = EditorWindow.focusedWindow;

        if (window == null || EditorWindowHistory.IsProtected(window)) return;

        EditorWindowHistory.RegisterClosed(window);
        window.Close();
    }

    [Shortcut("Window/Reopen Tab", KeyCode.T, ShortcutModifiers.Control | ShortcutModifiers.Shift)]
    private static void ReopenTab(ShortcutArguments args)
    {
        EditorWindowHistory.ReopenLast();
    }
}

[InitializeOnLoad]
#if UNITY_6000_5_OR_NEWER
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
public static class EditorWindowHistory
{
    private static readonly HashSet<string> PROTECTED_WINDOWS = new HashSet<string> { "MainToolbarWindow" };
    private static Stack<Type> closedWindows = new Stack<Type>();

    public static void RegisterClosed(EditorWindow window)
    {
        if (window == null) return;
        closedWindows.Push(window.GetType());
    }

    public static void ReopenLast()
    {
        if (closedWindows.Count == 0) return;
        Type type = closedWindows.Pop();
        EditorWindow.GetWindow(type);
    }

    public static bool IsProtected(EditorWindow window) => PROTECTED_WINDOWS.Contains(window.GetType().Name);
}
#endif
