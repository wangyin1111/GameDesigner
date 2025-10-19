#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

namespace GameDesigner
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(TimelineStateMachineView))]
    public class TimelineStateMachineViewEditor : StateMachineViewEditor
    {
        private SerializedProperty _animatorProperty;
        private SerializedProperty animatorProperty => _animatorProperty ??= SupportObject.FindProperty("animator");

        private SerializedProperty _directorProperty;
        private SerializedProperty directorProperty => _directorProperty ??= SupportObject.FindProperty("director");

        protected override void ResetPropertys()
        {
            base.ResetPropertys();
            _animatorProperty = null;
            _directorProperty = null;
        }

        protected override void OnDrawAnimationField()
        {
            EditorGUILayout.PropertyField(directorProperty, new GUIContent(PluginSetting.Language["director animation"], "director"));
            EditorGUILayout.PropertyField(animatorProperty, new GUIContent(PluginSetting.Language["New animation"], "animator"));
        }

        protected override void OnDrawActionPropertyField(StateAction action, SerializedProperty actionProperty)
        {
            var scRect = EditorGUILayout.GetControlRect(hasLabel: true, 18f, EditorStyles.popup);
            EditorGUI.BeginChangeCheck();
            var clipAssetProperty = actionProperty.FindPropertyRelative("clipAsset");
            EditorGUI.ObjectField(scRect, clipAssetProperty, typeof(PlayableAsset), new GUIContent(PluginSetting.Language["Playable Asset"], $"clipAsset -> length:{action.length}"));
            if (EditorGUI.EndChangeCheck())
            {
                if (clipAssetProperty.objectReferenceValue is PlayableAsset clip)
                {
                    action.clipName = clip.name;
                    action.length = (float)clip.duration;
                    SetDirty(Self);
                }
            }
        }

        protected override void OnPlayAnimation(StateAction action)
        {
            var view = (TimelineStateMachineView)Self;
            var animator = view.animator;
            EditorGUILayout.BeginHorizontal();
            var rect = EditorGUILayout.GetControlRect();
            if (GUI.Button(new Rect(rect.x + 45, rect.y, 30, rect.height), EditorGUIUtility.IconContent(animPlay ? "PauseButton" : "PlayButton")))
            {
                animPlay = !animPlay;
                playAction = action;
            }
            EditorGUI.BeginChangeCheck();
            action.animTime = GUI.HorizontalSlider(new Rect(rect.x + 75, rect.y, rect.width - 75, rect.height), action.animTime, 0f, action.animTimeMax);
            var normalizedTime = action.animTime / action.animTimeMax;
            EditorGUI.ProgressBar(new Rect(rect.x + 75, rect.y, rect.width - 75, rect.height), normalizedTime, $"动画进度:{action.animTime.ToString("f0")}");
            if (EditorGUI.EndChangeCheck())
            {
                animPlay = false;
                playAction = action;
                if (!EditorApplication.isPlaying)
                {
                    animator.Play(action.clipName, 0, normalizedTime);
                    animator.Update(0f);
                }
            }
            EditorGUILayout.EndHorizontal();
            if (animPlay && playAction == action && !EditorApplication.isPlaying)
            {
                elapsedTime += DeltaTime * action.state.animSpeed;
                normalizedTime = elapsedTime / action.length;
                action.animTime = normalizedTime / 1f * 100f;
                if (action.animTime >= action.animTimeMax)
                {
                    action.animTime = 0f;
                    elapsedTime = 0f;
                }
                animator.Play(action.clipName, action.Layer.LayerIndex, normalizedTime);
                animator.Update(0f);
            }
        }
    }
}
#endif