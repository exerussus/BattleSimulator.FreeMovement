using System;
using Game.Starter;

namespace App.Context.GameResults
{
    [Serializable]
    public class GameResultData
    {
        public string sessionId;
        public ResultData resultData;
    }
}