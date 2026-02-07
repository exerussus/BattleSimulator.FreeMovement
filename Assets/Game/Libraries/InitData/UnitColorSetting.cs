using System;
using Game.Features.Entity.Enums;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class UnitColorSetting
    {
        [SerializeField] private UnitColorType type;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private UnitStats modifier = new();

        public UnitColorType Type => type;
        public Color Color => color;
        public UnitStats Modifier => modifier;

        public static implicit operator UnitColorType(UnitColorSetting setting) => setting.Type;
    }
}