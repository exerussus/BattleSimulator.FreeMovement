namespace Game.Features.Behaviour
{
    public static class BehaviourData
    {
        public struct AttackProcess
        {
            public int TargetEntity;
            public bool NeedMove;
        }
        
        public struct LookingTargetProcess
        {
            public float NextCheckTime;
        }
    }
}