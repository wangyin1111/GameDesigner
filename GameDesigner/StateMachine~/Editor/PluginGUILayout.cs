#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class PluginGUILayout : Editor
{
    /// <summary>
    /// 结束水平向前移动
    /// </summary>
    public static void EndSpaceHorizontal()
    {
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
    }

    /// <summary>
    /// 开始水平向前移动几个格子
    /// </summary>
    public static void BeginStyleVertical(string name = "系统基础动作组件", string styleName = "ProgressBarBack")
    {
        BeginStyleVertical(new GUIContent(name), "dragtabdropwindow", styleName);
    }

    public static void BeginStyleVertical(GUIContent buttonContent, GUIStyle buttonStyle, GUIStyle verticalStyle)
    {
        GUILayout.Button(buttonContent, buttonStyle);
        EditorGUILayout.BeginVertical(verticalStyle);
    }

    /// <summary>
    /// 结束水平向前移动
    /// </summary>
    public static void EndStyleVertical()
    {
        EditorGUILayout.EndVertical();
    }
}
#endif