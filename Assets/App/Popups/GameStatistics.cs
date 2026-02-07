using App.Abstractions;
using App.Enums;
using App.Models.DI;
using Cysharp.Threading.Tasks;
using LitMotion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace App.Popups
{
    public class GameStatistics : AppPopup
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text result;
        [SerializeField] private TMP_Text dealDamage;
        [SerializeField] private TMP_Text takenDamage;
        [SerializeField] private TMP_Text playerUnitsStarted;
        [SerializeField] private TMP_Text enemyUnitsStarted;

        [Inject] private readonly AppContext _appContext;
        [Inject] private readonly AppRunner _appRunner;
        
        public override PopupType PopupType => PopupType.GameStatistic;
        protected override CanvasGroup CanvasGroup => canvasGroup;
        protected override MotionHandle ActivationHandle { get; set; }

        private MotionHandle _handle;
        
        private bool _canClick;
        
        public override void Initialize()
        {
            button.onClick.AddListener(SwitchToMainMenu);
        }

        private void SwitchToMainMenu()
        {
            if (!_canClick) return;
            _canClick = false;
            _handle.TryCancel();
            
            _appRunner.SwitchToPage(PageType.MainMenu);
        }

        public override UniTask OnActivate()
        {
            dealDamage.text = takenDamage.text = playerUnitsStarted.text = enemyUnitsStarted.text = "0";
            result.text = _appContext.lastGameResults.resultData.playerWon ? "Victory!" : "Defeat...";
            return UniTask.CompletedTask;
        }

        protected override void OnLoadDone()
        {
            _canClick = true;

            const float duration = 3f;
            _handle.TryCancel();
            _handle = LSequence.Create()
                .Join(CreateMotion(dealDamage, duration, 0, _appContext.lastGameResults.resultData.playerDealDamage))
                .Join(CreateMotion(takenDamage, duration, 0, _appContext.lastGameResults.resultData.playerTakenDamage))
                .Join(CreateMotion(playerUnitsStarted, duration, 0, _appContext.lastGameResults.resultData.playerStartUnitsAmount))
                .Join(CreateMotion(enemyUnitsStarted, duration, 0, _appContext.lastGameResults.resultData.enemyStartUnitsAmount))
                .Run();
        }

        private MotionHandle CreateMotion(TMP_Text tmp, float duration, float from, float to)
        {
            var f = (int)from;
            var t = (int)to;
            return LMotion.Create(f, t, duration)
                .WithOnComplete(() => tmp.text = t.ToString())
                .WithOnCancel(() => tmp.text = t.ToString())
                .Bind(tmp, (i, text) => { text.text = i.ToString(); });
        }
    }
}