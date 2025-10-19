#if UNITY_EDITOR
using InternalEditor;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.Profiling;

namespace GameDesigner
{
    /// <summary>
    /// 扩展矩形类Extension关键字
    /// </summary>
    public static class RectExtension
    {
        public static Rect ScaleSizeBy(this Rect rect, float scale, Vector2 pivotPoint)
        {
            Rect rect1 = rect;
            rect1.x -= pivotPoint.x;
            rect1.y -= pivotPoint.y;
            rect1.xMin *= scale;
            rect1.xMax *= scale;
            rect1.yMin *= scale;
            rect1.yMax *= scale;
            rect1.x += pivotPoint.x;
            rect1.y += pivotPoint.y;
            return rect1;
        }

        public static Vector2 TopLeft(this Rect r)
        {
            return new Vector2(r.x, r.y);
        }

        public static Vector2 TopRight(this Rect r)
        {
            return new Vector2(r.xMax, r.y);
        }
    }

    /// <summary>
    /// 图表编辑器-基类
    /// </summary>
    public abstract class GraphEditor : EditorWindow
    {
        public const float MaxCanvasSize = 10000f;
        private const float GridMinorSize = 10f;
        private const float GridMajorSize = 100f;
        public static Vector2 Center => new(MaxCanvasSize * 0.5f, MaxCanvasSize * 0.5f);
        [SerializeField]
        protected Vector2 scrollPosition;
        [SerializeField]
        protected Rect canvasSize;
        [SerializeField]
        protected float scale = 1.0f;
        protected Rect scaledCanvasSize => new(canvasSize.x * (1f / scale), canvasSize.y * (1f / scale), canvasSize.width * (1f / scale), canvasSize.height * (1f / scale));

        [SerializeField]
        private Rect worldViewRect;
        [SerializeField]
        private Vector2 offset;
        [SerializeField]
        protected Vector2 mousePosition;
        protected EventType currentType;
        protected Event currentEvent;
        private Rect scrollView;
        protected Vector2 dragStartPoint;
        protected float zoomLevel;

        protected float sizeMultiplier => 1f / Mathf.Max(0.25f, zoomLevel);

        protected static readonly Color kGridMinorColorDark = new Color(0f, 0f, 0f, 0.18f);
        protected static readonly Color kGridMajorColorDark = new Color(0f, 0f, 0f, 0.28f);
        protected static readonly Color kGridMinorColorLight = new Color(0f, 0f, 0f, 0.1f);
        protected static readonly Color kGridMajorColorLight = new Color(0f, 0f, 0f, 0.15f);

        protected static Color gridMinorColor => EditorGUIUtility.isProSkin ? kGridMinorColorDark : kGridMinorColorLight;
        protected static Color gridMajorColor => EditorGUIUtility.isProSkin ? kGridMajorColorDark : kGridMajorColorLight;

        private GUIStyle canvasBackground => "flow background";

        protected virtual void OnEnable()
        {
            scrollView = new Rect(0, 0, MaxCanvasSize, MaxCanvasSize);
            UpdateScrollPosition(Center);
        }


        protected void BeginWindow()
        {
            mousePosition = Event.current.mousePosition;
            currentType = Event.current.type;
            currentEvent = Event.current;
            canvasSize = GetCanvasSize();
            if (currentEvent.type == EventType.ScrollWheel)
            {
                var offset = (scaledCanvasSize.size - canvasSize.size) * 0.5f;
                scale -= currentEvent.delta.y / 100f;
                scale = Mathf.Clamp(scale, 0.05f, 1.0f);

                UpdateScrollPosition(scrollPosition - (scaledCanvasSize.size - canvasSize.size) * 0.5f + offset);
                Event.current.Use();
            }
            if (currentEvent.type == EventType.Repaint)
            {
                canvasBackground.Draw(scaledCanvasSize, false, false, false, false);
            }
            DrawGrid();
            var curScroll = GUI.BeginScrollView(scaledCanvasSize, scrollPosition, scrollView, GUIStyle.none, GUIStyle.none);
            UpdateScrollPosition(curScroll);
            mousePosition = Event.current.mousePosition;
        }

        protected void EndWindow()
        {
            DragCanvas();
            GUI.EndScrollView();
        }

        private static Matrix4x4 prevGuiMatrix;
        private static float kEditorWindowTabHeight;

        protected void ZoomableAreaBegin(Rect screenCoordsArea, float zoomScale, bool docked)
        {
            GUI.EndGroup();
            kEditorWindowTabHeight = (docked ? 19f : 22f);
            Rect rect = screenCoordsArea.ScaleSizeBy(1f / zoomScale, screenCoordsArea.TopLeft());
            rect.y += kEditorWindowTabHeight;
            GUI.BeginGroup(rect);
            prevGuiMatrix = GUI.matrix;
            Matrix4x4 matrix4x4 = Matrix4x4.TRS(rect.TopLeft(), Quaternion.identity, Vector3.one);
            Vector3 vector3 = Vector3.one;
            float single = zoomScale;
            float single1 = single;
            vector3.y = single;
            vector3.x = single1;
            Matrix4x4 matrix4x41 = Matrix4x4.Scale(vector3);
            GUI.matrix = matrix4x4 * matrix4x41 * matrix4x4.inverse * GUI.matrix;
        }

        protected void ZoomableAreaEnd()
        {
            GUI.matrix = prevGuiMatrix;
            GUI.EndGroup();
            GUI.BeginGroup(new Rect(0f, kEditorWindowTabHeight, Screen.width, Screen.height));
        }

        protected virtual Rect GetCanvasSize()
        {
            return new Rect(0, 20f, position.width, position.height);
        }

        protected void UpdateScrollPosition(Vector2 position)
        {
            offset += scrollPosition - position;
            scrollPosition = position;
            worldViewRect = new Rect(scaledCanvasSize);
            worldViewRect.y += scrollPosition.y;
            worldViewRect.x += scrollPosition.x;
        }

        private void DragCanvas()
        {
            if (currentEvent.button != 2)
                return;
            int controlID = GUIUtility.GetControlID(FocusType.Passive);
            switch (currentEvent.rawType)
            {
                case EventType.MouseDown:
                    GUIUtility.hotControl = controlID;
                    break;
                case EventType.MouseUp:
                    if (GUIUtility.hotControl == controlID)
                        GUIUtility.hotControl = 0;
                    break;
                case EventType.MouseDrag:
                    {
                        if (GUIUtility.hotControl == controlID)
                            UpdateScrollPosition(scrollPosition - currentEvent.delta * (1f / scale));
                    }
                    break;
            }
        }

        internal void BeginGraphGUI(Rect position, float zoomLevel)
        {
            //graphClientArea = position;
            this.zoomLevel = zoomLevel;
            if (Event.current.type == EventType.Repaint)
            {
                DrawGrid(position, zoomLevel);
            }
        }

        private void DrawGrid(Rect gridRect, float zoomLevel)
        {
            if (Event.current.type == EventType.Repaint)
            {
                Profiler.BeginSample("DrawGrid");
                EditorInternalApi.ApplyWireMaterial();
                GL.PushMatrix();
                GL.Begin(1);
                float t = Mathf.InverseLerp(0.1f, 1f, zoomLevel);
                DrawGridLines(gridRect, 10f, Color.Lerp(Color.clear, gridMinorColor, t));
                DrawGridLines(gridRect, 100f, Color.Lerp(gridMinorColor, gridMajorColor, t));
                GL.End();
                GL.PopMatrix();
                Profiler.EndSample();
            }
        }

        protected void DrawGrid()
        {
            if (Event.current.type == EventType.Repaint)
            {
                EditorInternalApi.ApplyWireMaterial();
                GL.PushMatrix();
                GL.Begin(1);
                float t = Mathf.InverseLerp(0.1f, 1f, scale);
                DrawGridLines(scaledCanvasSize, GridMinorSize, offset, Color.Lerp(Color.clear, gridMinorColor, t));
                DrawGridLines(scaledCanvasSize, GridMajorSize, offset, Color.Lerp(gridMinorColor, gridMajorColor, t));
                GL.End();
                GL.PopMatrix();
            }
        }

        protected void DrawGridLines(Rect rect, float gridSize, Vector2 offset, Color gridColor)
        {
            GL.Color(gridColor);
            for (float i = rect.x + (offset.x < 0f ? gridSize : 0f) + offset.x % gridSize; i < rect.x + rect.width; i = i + gridSize)
            {
                DrawLine(new Vector2(i, rect.y), new Vector2(i, rect.y + rect.height));
            }
            GL.Color(gridColor);
            for (float j = rect.y + (offset.y < 0f ? gridSize : 0f) + offset.y % gridSize; j < rect.y + rect.height; j = j + gridSize)
            {
                DrawLine(new Vector2(rect.x, j), new Vector2(rect.x + rect.width, j));
            }
        }

        private void DrawGridLines(Rect gridRect, float gridSize, Color gridColor)
        {
            GL.Color(gridColor);
            for (float num = gridRect.xMin - gridRect.xMin % gridSize; num < gridRect.xMax; num += gridSize)
            {
                DrawLine(new Vector2(num, gridRect.yMin), new Vector2(num, gridRect.yMax));
            }
            GL.Color(gridColor);
            for (float num2 = gridRect.yMin - gridRect.yMin % gridSize; num2 < gridRect.yMax; num2 += gridSize)
            {
                DrawLine(new Vector2(gridRect.xMin, num2), new Vector2(gridRect.xMax, num2));
            }
        }

        private void DrawLine(Vector2 p1, Vector2 p2)
        {
            GL.Vertex(p1);
            GL.Vertex(p2);
        }

        protected void DrawConnection(Vector3 start, Vector3 end, Color color, int arrows, bool offset, bool drawAAPolyLineOrBezier = true, int offsetValue = 6)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            var cross = Vector3.Cross((start - end).normalized, Vector3.forward);
            if (offset)
            {
                start += cross * offsetValue;
                end += cross * offsetValue;
            }

            if (drawAAPolyLineOrBezier)
            {
                Handles.color = color;
                Handles.DrawAAPolyLine(null, 3.0f, new Vector3[] { start, end });
                Vector3 vector3 = end - start;
                Vector3 vector31 = vector3.normalized;
                Vector3 vector32 = (vector3 * 0.5f) + start;
                vector32 -= cross * 0.5f;
                Vector3 vector33 = vector32 + vector31;
                for (int i = 0; i < arrows; i++)
                {
                    Vector3 center = vector33 + (10.0f * i * vector31) + (vector31 * 5.0f) - (5.0f * arrows * vector31);
                    DrawArrow(color, cross, vector31, center, 6.0f);
                }
            }
            else
            {
                float tangent = end.x > start.x ? end.x - start.x : start.x - end.x;
                if (tangent > 100)
                    tangent = 100;
                Handles.DrawBezier(start, end, start + new Vector3(tangent, 0), end - new Vector3(tangent, 0), color, null, 3.5f);
            }
        }

        private void DrawArrow(Color color, Vector3 cross, Vector3 direction, Vector3 center, float arrowSize)
        {
            var outlineWidth = 2f * sizeMultiplier;
            if (Event.current.type == EventType.Repaint)
            {
                Vector3[] array = new Vector3[4];
                array[0] = center + direction * arrowSize;
                array[1] = center - direction * arrowSize + cross * arrowSize;
                array[2] = center - direction * arrowSize - cross * arrowSize;
                array[3] = array[0];
                Shader.SetGlobalColor("_HandleColor", color);
                EditorInternalApi.ApplyWireMaterial();
                GL.Begin(4);
                GL.Color(color);
                GL.Vertex(array[0]);
                GL.Vertex(array[1]);
                GL.Vertex(array[2]);
                GL.End();
                Handles.color = color;
                Handles.DrawAAPolyLine((Texture2D)UnityEditor.Graphs.Styles.connectionTexture.image, outlineWidth, array);
            }
        }
    }
}
#endif