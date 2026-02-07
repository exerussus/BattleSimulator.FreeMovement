using Game.Features.Entity.Enums;
using Game.Features.Entity.MonoBehaviours;
using UnityEngine;

namespace Game.Libraries
{
    [CreateAssetMenu(fileName = "New ViewInfo", menuName = "Game/ViewInfo")]
    public class ViewInfo : ScriptableObject
    {
        [SerializeField] private UnitFormType form;
        [SerializeField] private UnitView prefab;

        public UnitFormType Form => form;
        public UnitView Prefab => prefab;
    }
}