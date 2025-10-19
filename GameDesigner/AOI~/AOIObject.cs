#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS || UNITY_WSA || UNITY_WEBGL
using Net.AOI;
using UnityEngine;
using UnityEngine.Events;
using Grid = Net.AOI.Grid;

namespace Net.Component
{
    public class AOIObject : MonoBehaviour, IGridObject
    {
        public long Identity { get; set; }
        public Vector3 Position { get => transform.position; set => transform.position = value; }
        public Grid Grid { get; set; }
        public bool MainRole { get; set; }

        public bool IsLocal;

#if UNITY_EDITOR
        public bool isDrawGrid = true;
        public bool DrawWire = true;
        public bool ShowText = true;
        public Color planeColor = Color.green;
        public Color textColor = Color.white;
#endif

        /// <summary>
        /// 当主角进入这个物体所在区域触发
        /// </summary>
        public UnityEvent OnMainRoleEnter;
        /// <summary>
        /// 当主角离开这个物体的区域触发
        /// </summary>
        public UnityEvent OnMainRoleExit;

        // Start is called before the first frame update
        void Start()
        {
            MainRole = IsLocal;
            AOIManager.I.world.Insert(this);
            if (Grid != null)
            {
                if (!IsLocal)//如果是其他玩家
                {
                    bool hasLocal = false;
                    foreach (var body in Grid)
                    {
                        var node = body as AOIObject;
                        if (node == null)
                            continue;
                        if (node.IsLocal)//如果在这里9宫格范围有本机玩家, 显示出来
                        {
                            hasLocal = true;
                            break;
                        }
                    }
                    if (hasLocal)
                        OnMainRoleEnter.Invoke();
                    else
                        OnMainRoleExit.Invoke();
                }
            }
        }

        void OnDestroy()
        {
            var instance = AOIManager.Instance;
            if (instance == null)
                return;
            instance.world.Remove(this);
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            if (!IsLocal)
                return;
            Draw();
        }

        private void OnDrawGizmosSelected()
        {
            if (IsLocal)
                return;
            if (!Application.isPlaying)
                return;
            if (AOIManager.I.world == null)
                return;
            Draw();
        }

        private void Draw()
        {
            if (Grid == null || !isDrawGrid)
                return;
            Gizmos.color = planeColor;
            GUI.color = textColor;
            for (int i = 0; i < Grid.Grids.Length; i++)
            {
                Draw(Grid.Grids[i]);
            }
        }

        private void Draw(Grid grid)
        {
            var pos = grid.Rect.center;
            var size = grid.Rect.size;
            if (AOIManager.I.world.GridType == GridType.Horizontal)
            {
                if (DrawWire)
                    Gizmos.DrawWireCube(new Vector3(pos.x, 0.5f, pos.y), new Vector3(size.x, 0.5f, size.y));
                else
                    Gizmos.DrawCube(new Vector3(pos.x, 0.1f, pos.y), new Vector3(size.x, 0.01f, size.y));
                if (ShowText) UnityEditor.Handles.Label(new Vector3(grid.Rect.x + 0.5f, 0.5f, grid.Rect.y + 1.5f), grid.Rect.position.ToString());
            }
            else
            {
                if (DrawWire)
                    Gizmos.DrawWireCube(new Vector3(pos.x, pos.y, 0), new Vector3(size.x, size.y, 1f));
                else
                    Gizmos.DrawCube(new Vector3(pos.x, pos.y, 0), new Vector3(size.x, size.y, 1f));
                if (ShowText) UnityEditor.Handles.Label(new Vector3(grid.Rect.x + 0.5f, grid.Rect.y + 1.5f, -0.5f), grid.Rect.position.ToString());
            }
        }
#endif

        public void OnInit()
        {
        }

        public virtual void OnEnter(IGridObject gridObject)
        {
            if (!MainRole)
                return;
            var node = gridObject as AOIObject;
            node.OnMainRoleEnter.Invoke();
        }

        public virtual void OnExit(IGridObject gridObject)
        {
            if (!MainRole)
                return;
            var node = gridObject as AOIObject;
            node.OnMainRoleExit.Invoke();
        }

        public virtual void OnEnterGrid(Grid enterGrid)
        {
        }

        public virtual void OnLeaveGrid(Grid leaveGrid)
        {
        }
    }
}
#endif