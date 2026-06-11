using System;
using UnityEngine;

namespace RtaQuest.Puzzle
{
    public class PuzzleCompletionEmitter : MonoBehaviour
    {
        public event Action<string> PuzzleCompleted;

        private bool hasCompleted;

        public void EmitComplete(string puzzleId)
        {
            if (hasCompleted) return;
            hasCompleted = true;
            PuzzleCompleted?.Invoke(puzzleId);
        }

        public void ResetEmitter()
        {
            hasCompleted = false;
        }
    }
}
