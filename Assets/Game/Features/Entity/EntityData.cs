
using Game.Libraries;

namespace Game.Features.Entity
{
    public static class EntityData
    {
        public struct UnitObject
        {
            public MonoBehaviours.UnitObject Value;
        }
        
        public struct UnitInfo
        {
            public UnitFormSetting Form;
            public UnitSizeSetting Size;
            public UnitColorSetting Color;
        }

        /// <summary> Юнит принадлежит игроку. Если данной метки нет - юнит считается противником. </summary>
        public struct PlayerMark
        {
            
        } 

        /// <summary> Юнит подлежит уничтожению. Во всей игровой логике необходимо игнорировать данную сущность. </summary>
        public struct DestroyProcess
        {
            public float EndTime;
        } 
    }
}