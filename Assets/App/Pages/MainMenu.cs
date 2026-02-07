
using App.Abstractions;
using App.Enums;
using App.Models.DI;
using LitMotion;
using UnityEngine;
using UnityEngine.UI;

namespace App.Pages
{
    public class MainMenu : AppPage
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button run;
        
        [Inject] private readonly AppRunner _appRunner;
        
        public override PageType PageType => PageType.MainMenu;
        protected override CanvasGroup CanvasGroup => canvasGroup;
        protected override MotionHandle ActivationHandle { get; set; }

        public override void Initialize()
        {
            run.onClick.AddListener(OnRun);
        }

        private void OnRun()
        {
            _appRunner.SwitchToPage(PageType.Game);
        }
    }
}