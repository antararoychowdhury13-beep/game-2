namespace RtaQuest.Puzzle
{
    public interface IPuzzle
    {
        void StartPuzzle();
        void CheckSolution();
        void CompletePuzzle();
        void ResetPuzzle();
        void ShowHint();
    }
}
