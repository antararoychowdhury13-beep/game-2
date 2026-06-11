using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RtaQuest.Puzzle
{
    public class LightAlignmentPuzzleController : MonoBehaviour, IPuzzle
    {
        [SerializeField] private string puzzleId = "m1_l1_first_flame";
        [SerializeField] private List<RotatableMirror> mirrors;
        [SerializeField] private LightReceiver finalReceiver;
        [SerializeField] private PuzzleCompletionEmitter completionEmitter;

        private bool completed;

        public void StartPuzzle()
        {
            completed = false;

            foreach (var mirror in mirrors)
            {
                mirror.AngleChanged += CheckSolution;
            }

            finalReceiver.HoldCompleted += CompletePuzzle;
            CheckSolution();
        }

        public void CheckSolution()
        {
            bool aligned = mirrors != null && mirrors.All(m => m.IsWithinTargetAngle());
            finalReceiver.SetEnabled(aligned);
        }

        public void CompletePuzzle()
        {
            if (completed) return;
            if (!mirrors.All(m => m.IsWithinTargetAngle())) return;

            completed = true;
            completionEmitter.EmitComplete(puzzleId);
        }

        public void ResetPuzzle()
        {
            completed = false;
            completionEmitter.ResetEmitter();

            foreach (var mirror in mirrors)
            {
                mirror.ResetRotation();
            }

            CheckSolution();
        }

        public void ShowHint()
        {
            // Hook into Hint UI with ContentManager using current puzzle state.
        }

        private void OnDestroy()
        {
            foreach (var mirror in mirrors)
            {
                mirror.AngleChanged -= CheckSolution;
            }

            finalReceiver.HoldCompleted -= CompletePuzzle;
        }
    }
}
