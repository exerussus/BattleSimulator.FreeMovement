
using App.Enums;
using Cysharp.Threading.Tasks;
using LitMotion;
using UnityEngine;

namespace App.Abstractions
{
    public abstract class AppPopup : MonoBehaviour
    {
        public abstract PopupType PopupType { get; }
        protected abstract CanvasGroup CanvasGroup { get; }
        protected abstract MotionHandle ActivationHandle { get; set; }
        private bool _isLoaded;
        private bool _isFirstUpdate;
        
        public virtual void Initialize() {}
        public virtual UniTask OnActivate() { return UniTask.CompletedTask; }

        public virtual async UniTask OnShow()
        {
            const float showDuration = 0.6f;
            ActivationHandle.TryCancel();
            ActivationHandle = LMotion.Create(CanvasGroup.alpha, 1f, showDuration).Bind(x => CanvasGroup.alpha = x);
            await ActivationHandle.ToUniTask();
            _isLoaded = true;
            _isFirstUpdate = true;
        }
        
        public virtual UniTask OnFocus() { return UniTask.CompletedTask; }
        
        public virtual UniTask OnUnfocus() { return UniTask.CompletedTask; }

        public virtual async UniTask OnHide()
        {
            _isLoaded = false;
            _isFirstUpdate = false;
            const float hideDuration = 0.4f;
            ActivationHandle.TryCancel();
            ActivationHandle = LMotion.Create(CanvasGroup.alpha, 0f, hideDuration).Bind(x => CanvasGroup.alpha = x);
            await ActivationHandle.ToUniTask();
        }
        
        public virtual UniTask OnDeactivate() { return UniTask.CompletedTask; }

        private void Update()
        {
            if (!_isLoaded) return;

            if (_isFirstUpdate)
            {
                _isFirstUpdate = false;
                OnLoadDone();
            }
            OnUpdate();
        }

        protected virtual void OnUpdate() { }
        protected virtual void OnLoadDone() { }
    }
}