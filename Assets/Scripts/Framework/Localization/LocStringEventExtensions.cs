using UnityEngine;
using System;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using XFramework;

public static partial class LocStringEventExtensions
{
    // 通用本地化键，不依赖具体项目的 Luban 生成类型。
    public static void SetText(this LocalizeStringEvent e, LocalSelectedData data, bool refresh = true)
    {
        e.StringReference.SetReference(data.Table, data.Value);
        if (refresh)
        {
            e.RefreshString();
        }
    }

    /// <summary>
    /// 直接使用表名和键值设置本地化文本
    /// </summary>
    public static void SetText(this LocalizeStringEvent e, string table, string key, bool refresh = true)
    {
        e.StringReference.SetReference(table, key);
        if (refresh)
        {
            e.RefreshString();
        }
    }

    /// <summary>
    /// 设置本地化字符串的变量值
    /// </summary>
    public static void SetVar(this LocalizeStringEvent e, string name, string value, bool refresh = true)
    {
        e.StringReference.Arguments = new object[] { new { name = name, value = value } };
        if (refresh)
        {
            e.RefreshString();
        }
    }
}
