using System.Collections.Generic;
using UnityEngine;

namespace Game.Features.Mobility.Models
{
    public sealed class SpatialCellsHandler
    {
        private List<int>[] _cells;

        private Vector2 _min;
        private int _cellsX;
        private int _cellsZ;
        private float _invCellSize;

        private MobilityAspect _aspect;

        public void Initialize(Vector2 min, Vector2 max, float cellSize, MobilityAspect aspect)
        {
            _min = min;
            _aspect = aspect;

            _invCellSize = 1f / cellSize;

            _cellsX = Mathf.CeilToInt((max.x - min.x) * _invCellSize);
            _cellsZ = Mathf.CeilToInt((max.y - min.y) * _invCellSize);

            var total = _cellsX * _cellsZ;
            _cells = new List<int>[total];

            for (int i = 0; i < total; i++) _cells[i] = new List<int>(8);
        }

        public void AddEntity(int entity, Vector3 position)
        {
            ref var node = ref _aspect.SpatialNode.Get(entity);

            if (node.Cell >= 0) return;

            var cell = CalculateCell(position);
            var list = _cells[cell];

            node.Cell = cell;
            node.Index = list.Count;

            list.Add(entity);
        }

        public void RemoveEntity(int entity)
        {
            ref var node = ref _aspect.SpatialNode.Get(entity);

            if (node.Cell < 0) return;

            RemoveFromCell(entity);

            node.Cell = -1;
            node.Index = -1;
        }

        public void UpdateEntityCell(int entity, Vector3 position)
        {
            ref var node = ref _aspect.SpatialNode.Get(entity);

            var newCell = CalculateCell(position);

            if (newCell == node.Cell) return;

            RemoveFromCell(entity);

            var newList = _cells[newCell];
            node.Cell = newCell;
            node.Index = newList.Count;
            newList.Add(entity);
        }

        private void RemoveFromCell(int entity)
        {
            ref var node = ref _aspect.SpatialNode.Get(entity);
            
            var list = _cells[node.Cell];
            var lastIndex = list.Count - 1;

            if (lastIndex < 0)
            {
                Debug.LogError("Spatial cell desync: removing from empty cell");
                return;
            }

            var lastEntity = list[lastIndex];

            if (node.Index != lastIndex)
            {
                list[node.Index] = lastEntity;
                _aspect.SpatialNode.Get(lastEntity).Index = node.Index;
            }

            list.RemoveAt(lastIndex);
        }

        private int CalculateCell(Vector3 position)
        {
            var x = Mathf.FloorToInt((position.x - _min.x) * _invCellSize);
            var z = Mathf.FloorToInt((position.z - _min.y) * _invCellSize);

            if (x < 0) x = 0;
            else if (x >= _cellsX) x = _cellsX - 1;

            if (z < 0) z = 0;
            else if (z >= _cellsZ) z = _cellsZ - 1;

            return x + z * _cellsX;
        }

        public bool GetEntities(Vector3 position, float radius, List<Hit> results)
        {
            results.Clear();
            var radiusSqr = radius * radius;

            var minX = Mathf.FloorToInt((position.x - radius - _min.x) * _invCellSize);
            var maxX = Mathf.FloorToInt((position.x + radius - _min.x) * _invCellSize);
            var minZ = Mathf.FloorToInt((position.z - radius - _min.y) * _invCellSize);
            var maxZ = Mathf.FloorToInt((position.z + radius - _min.y) * _invCellSize);

            if (minX < 0) minX = 0;
            if (minZ < 0) minZ = 0;
            if (maxX >= _cellsX) maxX = _cellsX - 1;
            if (maxZ >= _cellsZ) maxZ = _cellsZ - 1;

            for (var z = minZ; z <= maxZ; z++)
            {
                var rowOffset = z * _cellsX;

                for (var x = minX; x <= maxX; x++)
                {
                    var cell = _cells[x + rowOffset];

                    for (var i = 0; i < cell.Count; i++)
                    {
                        var entity = cell[i];
                        ref var pos = ref _aspect.Position.Get(entity);

                        var dx = pos.Value.x - position.x;
                        var dz = pos.Value.z - position.z;
                        var sqrDist = dx * dx + dz * dz;

                        if (sqrDist <= radiusSqr) results.Add(new Hit(entity, sqrDist));
                    }
                }
            }

            return results.Count > 0;
        }
        
#if UNITY_EDITOR
        public void DrawGizmos(bool drawGrid = true, bool drawOccupied = false)
        {
            if (_cells == null) return;

            var cellSize = 1f / _invCellSize;
            const float cellDrawHigh = 0.1f;

            if (!drawGrid && !drawOccupied) return;

            for (int z = 0; z < _cellsZ; z++)
            {
                for (int x = 0; x < _cellsX; x++)
                {
                    int index = x + z * _cellsX;
                    var worldMin = new Vector3(_min.x + x * cellSize, cellDrawHigh, _min.y + z * cellSize);
                    var worldMax = worldMin + new Vector3(cellSize, cellDrawHigh, cellSize);
                    var cellCenter = (worldMin + worldMax) * 0.5f;
                    var cellSizeVec = new Vector3(cellSize, 0f, cellSize);

                    if (drawOccupied && _cells[index].Count > 0)
                    {
                        Gizmos.color = new Color(0.3f, 0.5f, 0.8f, 0.35f);
                        Gizmos.DrawCube(cellCenter, cellSizeVec);
                    }

                    if (drawGrid)
                    {
                        Gizmos.color = Color.magenta;
                        Gizmos.DrawWireCube(cellCenter, cellSizeVec);
                    }
                }
            }
        }
#endif

        public readonly struct Hit
        {
            public readonly int Entity;
            public readonly float SqrDistance;

            public Hit(int entity, float sqrDistance)
            {
                Entity = entity;
                SqrDistance = sqrDistance;
            }
        }
    }
}
