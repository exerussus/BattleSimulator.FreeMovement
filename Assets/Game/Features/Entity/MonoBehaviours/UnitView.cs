using UnityEngine;

namespace Game.Features.Entity.MonoBehaviours
{
    public class UnitView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer meshRenderer;

        public MeshRenderer MeshRenderer => meshRenderer;
    }
}