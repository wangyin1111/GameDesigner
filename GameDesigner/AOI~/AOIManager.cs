#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using UnityEngine;
using Net.AOI;
using Net.Common;
using Grid = Net.AOI.Grid;

namespace Net.Component
{
    public class AOIManager : SingletonMono<AOIManager>
    {
        public GridWorld world = new();
        public UnityEngine.Vector2 offset = new(-500f, -500f);
        public UnityEngine.Vector2 cellSize = new(20f, 20f);
        public UnityEngine.Vector2 worldSize = new(1000f, 1000f);
#if UNITY_EDITOR
        public bool showGrid = true;
        public bool showText;
        public UnityEngine.Color planeColor = UnityEngine.Color.cyan;
        public UnityEngine.Color textColor = UnityEngine.Color.white;
#endif

        protected override void Awake()
        {
            base.Awake();
            InitAOI();
        }

        public void InitAOI()
        {
            world.Init(offset, cellSize, worldSize);
        }

        private void Update()
        {
            world.Update();
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!showGrid)
                return;
            Gizmos.color = planeColor;
            GUI.color = textColor;
            for (int i = 0; i < world.Grids.Length; i++)
            {
                Draw(world.Grids[i]);
            }
        }

        private void Draw(Grid grid)
        {
            var pos = grid.Rect.center;
            var size = grid.Rect.size;
            if (world.GridType == GridType.Horizontal)
                Gizmos.DrawWireCube(new UnityEngine.Vector3(pos.x, 0f, pos.y), new UnityEngine.Vector3(size.x, 0, size.y));
            else
                Gizmos.DrawWireCube(new UnityEngine.Vector3(pos.x, pos.y, 0f), new UnityEngine.Vector3(size.x, size.y, 0));
            if (showText)
            {
                if (world.GridType == GridType.Horizontal)
                    UnityEditor.Handles.Label(new UnityEngine.Vector3(grid.Rect.x + 0.5f, 1f, grid.Rect.y + 1.5f), grid.Rect.position.ToString());
                else
                    UnityEditor.Handles.Label(new UnityEngine.Vector3(grid.Rect.x + 0.5f, grid.Rect.y + 1.5f, 0f), grid.Rect.position.ToString());
            }
        }
#endif
    }
}
#endif