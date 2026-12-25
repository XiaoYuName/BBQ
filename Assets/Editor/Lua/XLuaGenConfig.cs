using System;
using System.Collections.Generic;
using CSObjectWrapEditor;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace XFramework.Editor
{
    public static class XLuaGenConfig
    {
        [GenPath] public static string OutputPath = "Assets/Scripts/Game/Generated/XLua/";

        [LuaCallCSharp] public static List<Type> LuaCallCSharp = new()
        {
            typeof(LuaBridge)
        };

        [CSharpCallLua] public static List<Type> CSharpCallLua = new()
        {
            typeof(Action), typeof(Action<float>), typeof(Action<string, int>),
            typeof(Action<LuaTable>), typeof(Action<LuaTable, float>),
            typeof(Func<string, GameObject, LuaTable>), typeof(UnityAction)
        };

        // Keep the common Unity surface for reflection without generating obsolete Unity API wrappers.
        [ReflectionUse] public static List<Type> ReflectionUse = new()
        {
            typeof(UnityEngine.Object), typeof(GameObject), typeof(Component), typeof(Behaviour),
            typeof(MonoBehaviour), typeof(Transform), typeof(RectTransform), typeof(Vector2),
            typeof(Vector3), typeof(Color), typeof(Time), typeof(Debug),
            typeof(Selectable), typeof(Button), typeof(Button.ButtonClickedEvent), typeof(Graphic),
            typeof(Image), typeof(TMP_Text), typeof(UnityEventBase), typeof(UnityEvent),
            typeof(LuaBehaviour)
        };
    }
}
