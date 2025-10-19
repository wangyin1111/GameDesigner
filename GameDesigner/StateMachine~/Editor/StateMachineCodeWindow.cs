#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GameDesigner
{
    public class StateMachineCodeWindow : EditorWindow
    {
        private string codeText;
        private Vector2 scrollPosition;

        public static void ShowWindow(string codeText)
        {
            GetWindow<StateMachineCodeWindow>("状态机代码生成器", true).codeText = codeText;
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            EditorGUILayout.TextArea(codeText);
            EditorGUILayout.EndScrollView();
        }
    }
}
#endif