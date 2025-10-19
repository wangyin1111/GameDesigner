using Net.System;
using System.Collections;
using System.Collections.Generic;

namespace Net.AOI
{
    /// <summary>
    /// 格子类
    /// </summary>
    public class Grid : IEnumerable<IGridObject>, IEnumerable
    {
        public int Id;
        public Rect Rect;
        public Grid[] Grids;//九宫格列表
        public FastListSafe<IGridObject> Objects = new();//格子的物体
        public object Data;

        public Grid()
        {
            Grids = new Grid[0]; //不能直接给9个格子, 因为边界格子没有九个
        }

        public Grid(int id, Rect rect) : this()
        {
            Id = id;
            Rect = rect;
        }

        /// <summary>
        /// 获取九宫格的所有物体
        /// </summary>
        /// <returns></returns>
        public List<IGridObject> GetObjects()
        {
            var gridObjects = new List<IGridObject>();
            foreach (var gridBody in this)
                gridObjects.Add(gridBody);
            return gridObjects;
        }

        public IEnumerator<IGridObject> GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        public struct Enumerator : IEnumerator<IGridObject>, IEnumerator
        {
            private readonly Grid grid;
            private int index;
            private int gridInx;
            private IGridObject current;
            public readonly IGridObject Current => current;
            readonly object IEnumerator.Current => Current;
            internal Enumerator(Grid grid)
            {
                this.grid = grid;
                index = 0;
                gridInx = 0;
                current = default;
            }
            public bool MoveNext()
            {
                var grid = this.grid;
            J: if (gridInx < grid.Grids.Length)
                {
                    var gridObjects = grid.Grids[gridInx].Objects;
                    if (index < gridObjects.Count)
                    {
                        current = gridObjects[index];
                        index++;
                        return true;
                    }
                    else
                    {
                        index = 0;
                        gridInx++;
                        goto J;
                    }
                }
                current = default;
                return false;
            }
            void IEnumerator.Reset()
            {
                index = 0;
                gridInx = 0;
                current = default;
            }
            public void Dispose()
            {
            }
        }
        public override string ToString()
        {
            return $"ID:{Id} Rect:{Rect} Objs:{Objects.Count}";
        }
    }
}
