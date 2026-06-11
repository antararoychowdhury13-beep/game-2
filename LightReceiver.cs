using System;
using UnityEngine;

namespace RtaQuest.Puzzle
{
    public class LightReceiver : MonoBehaviour
    {
        [SerializeField] private float requiredHoldSeconds = 2.5f;

        public event Action HoldCompleted;

        private bool isEnabled;
        private float holdTimer;

        public void SetEnabled(bool enabled)
        {
            isEnabled = enabled;
            if (!isEnabled) holdTimer = 0f;
            // Update glow/affordance visual here.
        }

        public void TickHold(bool isHolding, float deltaTime)
        {
            if (!isEnabled) return;

            if (!isHolding)
            {
                holdTimer = 0f;
                return;
            }

            holdTimer += deltaTime;

            if (holdTimer >= requiredHoldSeconds)
            {
                HoldCompleted?.Invoke();
                holdTimer = 0f;
            }
        }
    }
}
