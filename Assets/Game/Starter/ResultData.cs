using System;

namespace Game.Starter
{
    /// <summary> Статистика игры, которая возвращается на колбэке. </summary>
    [Serializable]
    public struct ResultData
    {
        public bool playerWon;
        public float playerDealDamage;
        public float playerTakenDamage;
        public int playerStartUnitsAmount;
        public int enemyStartUnitsAmount;

        public override string ToString()
        {
            return $"GAME OVER REPORT:\n" +
                   $"\tPlayer Won : {playerWon}\n" +
                   $"\tPlayerDealDamage : {playerDealDamage}\n" +
                   $"\tPlayerTakenDamage : {playerTakenDamage}\n" +
                   $"\tPlayerStartUnitsAmount : {playerStartUnitsAmount}\n" +
                   $"\tEnemyStartUnitsAmount : {enemyStartUnitsAmount}";
        }
    }
}