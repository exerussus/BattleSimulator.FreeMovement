using UnityEngine;

namespace Game.Libraries
{
    [CreateAssetMenu(menuName = "Game/New InitData")]
    public class InitData : ScriptableObject
    {
        public float simulationSpeed = 1;
        public int playerUnitsAmount = 20;
        public int enemyUnitsAmount = 20;
        public float physicalSizeMultiply = 0.5f;
        public Vector2 worldMinPos = new Vector2(40, 30);
        public Vector2 worldMaxPos = new Vector2(60, 70);
        public MoveSettings moveSettings = new();
        public AttackSettings attackSettings = new();
        public BehaviourSettings behaviourSettings = new();
        public UnitStats baseUnitStats = new(attack: 10, hp: 100, speed: 10, attackSpeed: 1);
        public UnitColorSetting[] colorSettings;
        public UnitSizeSetting[] sizeSettings;
        public UnitFormSetting[] formSettings;
    }
}