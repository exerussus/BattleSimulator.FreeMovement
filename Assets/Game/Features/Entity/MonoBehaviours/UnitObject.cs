using System;
using Game.Features.Entity.Enums;
using LitMotion;
using UnityEngine;

namespace Game.Features.Entity.MonoBehaviours
{
    [SelectionBase]
    public class UnitObject : MonoBehaviour
    {
        private UnitView _view;
        private Color _defaultColor = Color.white;
        private Vector3 _defaultSize = Vector3.one;
        private MaterialPropertyBlock _mpb;
        
        public UnitView View => _view;
        
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        
        public void ShowView(UnitView view, Color color, float physicalScale)
        {
            _view = view;
            _defaultColor = color;
            _defaultSize = Vector3.one * physicalScale;
            _mpb = new MaterialPropertyBlock();
            _view.transform.SetParent(transform);
            _view.transform.localPosition = Vector3.zero;
            _view.transform.localScale = Vector3.zero;

            InvokeSpawnAnimation();
        }
        
        public void InvokeAnimation(UnitAnimationType animationType)
        {
            switch (animationType)
            {
                case UnitAnimationType.Hurt:
                    InvokeHurtAnimation();
                    break;
                case UnitAnimationType.Spawn:
                    InvokeSpawnAnimation();
                    break;
                case UnitAnimationType.Death:
                    InvokeDeathAnimation();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
            }
        }

        #region DEATH ANIMATION

        private MotionHandle _deathHandle;
        
        private void InvokeDeathAnimation()
        {
            _spawnHandle.TryCancel();
            _hurtHandle.TryCancel();
            _deathHandle.TryCancel();
            
            SetColor(_defaultColor);
            
            const float duration = 0.5f;
            
            _deathHandle = LMotion.Create(0, duration, duration)
                .Bind(this, (currentTime, charView) =>
                {
                    var multiply = (duration - currentTime) / duration;
                    charView._view.transform.localScale = _defaultSize * multiply;
                });
        }

        #endregion
        
        #region SPAWN ANIMATION

        private MotionHandle _spawnHandle;
        
        private void InvokeSpawnAnimation()
        {
            _spawnHandle.TryCancel();
            _hurtHandle.TryCancel();
            _deathHandle.TryCancel();
            
            SetColor(_defaultColor);
            
            const float duration = 0.5f;
            
            _deathHandle = LMotion.Create(0, duration, duration)
                .Bind(this, (currentTime, charView) =>
                {
                    var multiply = currentTime / duration;
                    charView._view.transform.localScale = _defaultSize * multiply;
                });
        }

        #endregion
        
        #region HURT ANIMATION
        
        private MotionHandle _hurtHandle;
        private bool _hurtIsWhiteState;
        private float _hurtEndTime;
        

        private void InvokeHurtAnimation()
        {
            _hurtHandle.TryCancel();
            
            const float duration = 0.2f;
            const int amount = 3;
            const float timeStep = duration / ((amount * 2) + 1);
            
            _hurtIsWhiteState = true;
            _hurtEndTime = timeStep;
            
            SetColor(Color.white);

            _hurtHandle = LMotion.Create(0, duration, duration)
                .WithOnComplete(() =>
                {
                    SetColor(_defaultColor);
                })
                .Bind(this, (currentTime, charView) =>
                {
                    if (currentTime < charView._hurtEndTime) return;

                    charView._hurtEndTime += timeStep;

                    if (charView._hurtIsWhiteState) charView.SetColor(_defaultColor);
                    else charView.SetColor(Color.gray3);
                    charView._hurtIsWhiteState = !charView._hurtIsWhiteState;
                });
        }
        
        public void Reset()
        {
            _hurtHandle.TryCancel();
            _view.transform.localScale = _defaultSize;
            SetColor(_defaultColor);
        }

        private void SetColor(Color color)
        {
            _mpb.SetColor(BaseColor, color);
            _view.MeshRenderer.SetPropertyBlock(_mpb);
        }

        #endregion
    }
}