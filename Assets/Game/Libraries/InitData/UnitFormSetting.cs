using System;
using Game.Features.Entity.Enums;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class UnitFormSetting
    {
        [SerializeField] private UnitFormType type;
        [SerializeField] private UnitStats modifier = new();

        public UnitFormType Type => type;
        public UnitStats Modifier => modifier;

        public static implicit operator UnitFormType(UnitFormSetting setting) => setting.Type;
    }
}