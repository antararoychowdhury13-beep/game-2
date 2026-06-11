using System;
using UnityEngine;

namespace RtaQuest.Puzzle
{
    public class RotatableMirror : MonoBehaviour
    {
        [SerializeField] private float targetAngle;
        [SerializeField] private float threshold = 5f;
        [SerializeField] private float dragSensitivity = 0.4f;

        public event Action AngleChanged;

        private float currentAngle;

        public bool IsWithinTargetAngle()
        {
            float delta = Mathf.Abs(Mathf.DeltaAngle(currentAngle, targetAngle));
            return delta <= threshold;
        }

        public void RotateByDrag(float dragDeltaX)
        {
            currentAngle += dragDeltaX * dragSensitivity;
            transform.localRotation = Quaternion.Euler(0, 0, currentAngle);
            AngleChanged?.Invoke();
        }

        public void ResetRotation()
        {
            currentAngle = 0f;
            transform.localRotation = Quaternion.identity;
            AngleChanged?.Invoke();
        }
    }
}
