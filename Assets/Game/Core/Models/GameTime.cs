using System;
using UnityEngine;

namespace Game.Core.Models
{
    /// <summary> Внутренний счетчик времени, для управления скоростью игры без вмешательства в Unity Api. </summary>
    [Serializable]
    public class GameTime
    {
        [SerializeField] private float time;
        [SerializeField] private float deltaTime;

        public float Time => time;
        public float DeltaTime => deltaTime;

        public void Update(float deltaTime)
        {
            this.deltaTime = deltaTime;
            time += deltaTime;
        }

        public void ForceSetTime(float time)
        {
            this.time = time;
            deltaTime = 0;
        }
    }
}