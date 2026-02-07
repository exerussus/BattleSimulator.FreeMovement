using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Features.Ui.MonoBehaviours
{
    public class GameUiPanel : MonoBehaviour
    {
        [SerializeField] private Button startBattle;
        [SerializeField] private Button reroll;
        
        public event Action OnInputStart;
        public event Action OnInputReroll;

        private void Awake()
        {
            startBattle.onClick.AddListener(() => OnInputStart?.Invoke());
            reroll.onClick.AddListener(() => OnInputReroll?.Invoke());
        }

        private void OnDestroy()
        {
            startBattle.onClick.RemoveAllListeners();
            reroll.onClick.RemoveAllListeners();
            OnInputStart = null;
            OnInputReroll = null;
        }

        public void SetButtonsActive(bool isActive)
        {
            startBattle.gameObject.SetActive(isActive);
            reroll.gameObject.SetActive(isActive);
        }
    }
}