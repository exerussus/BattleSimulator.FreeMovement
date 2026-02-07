using System;
using System.Collections.Generic;
using App.Abstractions;
using App.Enums;
using App.Extensions;
using App.Models.DI;
using App.MonoBehaviours;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace App
{
    /// <summary>
    /// Простой раннер приложения, который проинициализирует стартовые системы, соберёт зависимости для инъекции и создаст
    /// простую навигацию между страницами приложения.
    /// </summary>
    public class AppRunner : MonoBehaviour
    {
        [SerializeField] private AppContext appContext;
        [SerializeField] private Object[] sharedObjects;
        [SerializeField] private LoadingScreen screen;
        [SerializeField] private AppPage[] allPages;
        [SerializeField] private AppPopup[] allPopups;

        private DependenciesContainer _container;
        private bool _isChangingPopup;
        private AppPage _currentPage;
        private AppPage _defaultPage;
        private readonly Stack<AppPopup> _popupStack = new();
        private readonly Dictionary<PopupType, AppPopup> _popupsDict = new();
        private readonly Dictionary<PageType, AppPage> _pagesDict = new();

        private bool _isChangingPage;

        private void Awake()
        {
            screen.gameObject.SetActive(true);
            
            _container = new();

            if (!sharedObjects.IsNullOrEmpty())
            {
                foreach (var sharedObject in sharedObjects) _container.Add(sharedObject);
                foreach (var sharedObject in sharedObjects) if (sharedObject is IInitializable initializable) initializable.Initialize();
            }

            _container.Add(this);
            _container.Add(_container);
            _container.Add(appContext);

            _defaultPage = allPages[0];
            
            foreach (var page in allPages) page.gameObject.SetActive(false);
            foreach (var page in allPages) _pagesDict.Add(page.PageType, page);
            foreach (var popup in allPopups) _popupsDict.Add(popup.PopupType, popup);
            foreach (var page in allPages) _container.TryInjectFields(page);
            foreach (var popup in allPopups) _container.TryInjectFields(popup);
            foreach (var page in allPages) page.Initialize();
            foreach (var popup in allPopups) popup.Initialize();
        }

        private void Start()
        {
            SwitchWithFakeLoading(_defaultPage.PageType, 1f).Forget(Debug.LogException);
        }

#if UNITY_EDITOR

        private void OnDestroy()
        {
            appContext.Clear();
        }
    
#endif

        public void OpenPopup(PopupType popupType)
        {
            if (!_popupsDict.TryGetValue(popupType, out var popup))
            {
                Debug.LogError($"Popup {popupType} is not exist.");
                return;
            }

            OpenPopupInternal(popup).Forget(Debug.LogException);
        }
        
        public void CloseActivePopup()
        {
            if (_popupStack.Count == 0)
                return;

            CloseActivePopupInternal().Forget(Debug.LogException);
        }

        private async UniTask SwitchWithFakeLoading(PageType pageType, float duration)
        {
            if (!screen.gameObject.activeSelf) await screen.Show();
            await UniTask.Delay(System.TimeSpan.FromSeconds(duration));
            SwitchToPage(pageType);
        }
        
        public void SwitchToPage(PageType pageType, bool withScreen = false)
        {
            if (!_pagesDict.TryGetValue(pageType, out var page))
            {
                Debug.LogError($"Page {pageType.ToString()} is not exist.");
                return;
            }

            NavigateTo(page, withScreen).Forget(Debug.LogException);
        }
        
        private async UniTask OpenPopupInternal(AppPopup popup)
        {
            if (_isChangingPopup)
            {
                Debug.LogWarning($"Popup {popup} ignored: popup transition in progress.");
                return;
            }

            _isChangingPopup = true;

            try
            {
                if (_popupStack.Count > 0)
                {
                    var current = _popupStack.Peek();
                    await current.OnUnfocus();
                }

                _popupStack.Push(popup);

                popup.gameObject.SetActive(true);
                await popup.OnActivate();
                await popup.OnShow();
                await popup.OnFocus();
            }
            finally
            {
                _isChangingPopup = false;
            }
        }
        
        private async UniTask CloseActivePopupInternal()
        {
            if (_isChangingPopup) return;

            _isChangingPopup = true;

            try
            {
                var popup = _popupStack.Pop();

                await popup.OnUnfocus();
                await popup.OnHide();
                await popup.OnDeactivate();
                popup.gameObject.SetActive(false);

                if (_popupStack.Count > 0)
                {
                    var previous = _popupStack.Peek();
                    await previous.OnFocus();
                }
            }
            finally
            {
                _isChangingPopup = false;
            }
        }
        
        private async UniTask CloseAllPopups()
        {
            if (_popupStack.Count == 0)
                return;

            _isChangingPopup = true;

            try
            {
                var focusedPopup = _popupStack.Peek();
                await focusedPopup.OnUnfocus();

                while (_popupStack.Count > 0)
                {
                    var popup = _popupStack.Pop();
                    await popup.OnHide();
                    await popup.OnDeactivate();
                    popup.gameObject.SetActive(false);
                }
            }
            finally
            {
                _isChangingPopup = false;
            }
        }
        
        private async UniTask NavigateTo(AppPage page, bool withScreen = false)
        {
            if (_isChangingPage)
            {
                Debug.LogWarning($"Page switch to {page} ignored: navigation in progress.");
                return;
            }

            if (page == _currentPage)
                return;

            _isChangingPage = true;

            try
            {
                if (_popupStack.Count > 0) await CloseAllPopups();

                if (_currentPage != null)
                {
                    await _currentPage.OnHide();

                    if (withScreen && !screen.gameObject.activeSelf) await screen.Show();

                    await _currentPage.OnDeactivate();
                    _currentPage.gameObject.SetActive(false);
                }

                _currentPage = page;
                _currentPage.gameObject.SetActive(true);
                await _currentPage.OnActivate();
                await _currentPage.OnShow();

                if (screen.gameObject.activeSelf) await screen.Hide();
            }
            finally
            {
                _isChangingPage = false;
                if (screen.gameObject.activeSelf) await screen.Hide();
            }
        }
    }
}