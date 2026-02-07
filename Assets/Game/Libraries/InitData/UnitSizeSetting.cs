using System;
using Game.Features.Entity.Enums;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class UnitSizeSetting
    {
        [SerializeField] private UnitSizeType type;
        [SerializeField] private float physicalScaleMultiply = 1;
        [SerializeField] private UnitStats modifier = new();

        public UnitSizeType Type => type;
        public float PhysicalScaleMultiply => physicalScaleMultiply;
        public UnitStats Modifier => modifier;

        public static implicit operator UnitSizeType(UnitSizeSetting setting) => setting.Type;
    }
}