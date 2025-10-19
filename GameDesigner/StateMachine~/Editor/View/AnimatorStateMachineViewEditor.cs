#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GameDesigner
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(AnimatorStateMachineView))]
    public class AnimatorStateMachineViewEditor : StateMachineViewEditor
    {
        private SerializedProperty _animatorProperty;
        private SerializedProperty animatorProperty => _animatorProperty ??= SupportObject.FindProperty("animator");

        protected override void ResetPropertys()
        {
            base.ResetPropertys();
            _animatorProperty = null;
        }

        protected override void OnDrawAnimationField()
        {
            EditorGUILayout.PropertyField(animatorProperty, new GUIContent(PluginSetting.Language["New animation"], "animator"));
        }

        protected override void OnPlayAnimation(StateAction action)
        {
            var view = (AnimatorStateMachineView)Self;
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
                    StateAction.SetBlendTreeParameter(action, view.animator);
                    animator.Play(action.clipName, 0, normalizedTime);
                    animator.Update(0f);
                }
            }
            EditorGUILayout.EndHorizontal();
            if (animPlay && playAction == action && !EditorApplication.isPlaying)
            {
                StateAction.SetBlendTreeParameter(action, view.animator);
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