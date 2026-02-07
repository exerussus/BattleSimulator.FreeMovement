using App.Context.GameResults;
using Game.Libraries;
using UnityEngine;

namespace App
{
    [CreateAssetMenu(fileName = "AppContext", menuName = "App/AppContext")]
    public class AppContext : ScriptableObject
    {
        public string currentSessionId;
        public GameResultData lastGameResults;
        public InitData gameInitData;

        public void Clear()
        {
            currentSessionId = "";
            lastGameResults = new();
        }
    }
}