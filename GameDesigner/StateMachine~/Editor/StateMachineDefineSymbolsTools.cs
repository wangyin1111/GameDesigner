#if UNITY_EDITOR
using UnityEditor;

namespace GameDesigner
{
    public class StateMachineDefineSymbolsTools
    {
        [MenuItem("GameDesigner/StateMachine/启用Shader网格动画")]
        private static void EnableShaderMeshAnimated()
        {
            var currentBuildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            var defineSymbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(currentBuildTargetGroup);
            if (!defineSymbols.Contains("SHADER_ANIMATED"))
                defineSymbols += ";SHADER_ANIMATED";
            PlayerSettings.SetScriptingDefineSymbolsForGroup(currentBuildTargetGroup, defineSymbols);
            AssetDatabase.Refresh();
        }

        [MenuItem("GameDesigner/StateMachine/关闭Shader网格动画")]
        private static void DisableShaderMeshAnimated()
        {
            var currentBuildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            var defineSymbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(currentBuildTargetGroup);
            if (defineSymbols.Contains("SHADER_ANIMATED"))
                defineSymbols = defineSymbols.Replace("SHADER_ANIMATED", "");
            PlayerSettings.SetScriptingDefineSymbolsForGroup(currentBuildTargetGroup, defineSymbols);
            AssetDatabase.Refresh();
        }

        [MenuItem("GameDesigner/StateMachine/启用新序列化版本状态")]
        private static void EnableNew()
        {
            var currentBuildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            var defineSymbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(currentBuildTargetGroup);
            if (!defineSymbols.Contains("STATE_MACHINE_OLD"))
                defineSymbols += ";STATE_MACHINE_OLD";
            PlayerSettings.SetScriptingDefineSymbolsForGroup(currentBuildTargetGroup, defineSymbols);
            AssetDatabase.Refresh();
        }

        [MenuItem("GameDesigner/StateMachine/启用兼容旧版本序列化状态")]
        private static void EnableOld()
        {
            var currentBuildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            var defineSymbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(currentBuildTargetGroup);
            if (defineSymbols.Contains("STATE_MACHINE_OLD"))
                defineSymbols = defineSymbols.Replace("STATE_MACHINE_OLD", "");
            PlayerSettings.SetScriptingDefineSymbolsForGroup(currentBuildTargetGroup, defineSymbols);
            AssetDatabase.Refresh();
        }
    }
}
#endif