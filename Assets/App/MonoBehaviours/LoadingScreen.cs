
using Cysharp.Threading.Tasks;
using LitMotion;
using UnityEngine;
using UnityEngine.UI;

namespace App.MonoBehaviours
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image image;
        [SerializeField] private float rotationSpeed = 10;
        
        private MotionHandle _handle;
        
        public async UniTask Show()
        {
            _handle.TryCancel();
            gameObject.SetActive(true);
            
            const float showDuration = 0.2f;
            
            _handle = LMotion.Create(canvasGroup.alpha, 1f, showDuration).Bind(x => canvasGroup.alpha = x);
            await _handle.ToUniTask();
        }
        
        public async UniTask Hide()
        {
            _handle.TryCancel();
            
            const float hideDuration = 0.2f;
            
            _handle = LMotion.Create(canvasGroup.alpha, 0f, hideDuration).Bind(x => canvasGroup.alpha = x);
            await _handle.ToUniTask();
            
            gameObject.SetActive(false);
        }

        private void Update()
        {
            image.transform.Rotate(new Vector3(0, 0, rotationSpeed * Time.deltaTime), Space.Self);
        }
    }
}