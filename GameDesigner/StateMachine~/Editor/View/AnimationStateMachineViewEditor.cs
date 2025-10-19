#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GameDesigner
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(AnimationStateMachineView))]
    public class AnimationStateMachineViewEditor : StateMachineViewEditor
    {
        private SerializedProperty _animationProperty;
        private SerializedProperty animationProperty => _animationProperty ??= SupportObject.FindProperty("animation");

        protected override void ResetPropertys()
        {
            base.ResetPropertys();
            _animationProperty = null;
        }

        protected override void OnDrawAnimationField()
        {
            EditorGUILayout.PropertyField(animationProperty, new GUIContent(PluginSetting.Language["Old animation"], "animation"));
        }

        protected override void OnPlayAnimation(StateAction action)
        {
            var view = (AnimationStateMachineView)Self;
            var animation = view.animation;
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
                    var clip = animation[action.clipName].clip;
                    float time = clip.length * normalizedTime;
                    clip.SampleAnimation(view.gameObject, time);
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
                var clip = animation[action.clipName].clip;
                clip.SampleAnimation(view.gameObject, normalizedTime);
            }
        }
    }
}
#endif