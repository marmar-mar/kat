using Microsoft.Xna.Framework;

namespace CatMergeRowPaw.Controllers
{
    public class MergeController
    {
        public Board Board { get; }
        private readonly MergeSystem _mergeSystem;

        public int CurrentLevel => _mergeSystem.CurrentLevel;
        public int MaxLevel => _mergeSystem.MaxLevel;
        public bool IsFinalLevel => _mergeSystem.IsFinalLevel;

        public MergeController()
        {
            Board = new Board(10, 10);
            _mergeSystem = new MergeSystem();
        }

        public void Initialize()
        {
            _mergeSystem.StartLevel(Board, 1);
        }

        public bool IsLevelComplete()
        {
            return _mergeSystem.IsLevelComplete(Board);
        }

        public void PrepareNextLevel()
        {
            _mergeSystem.PrepareNextLevel(Board);
        }

        public bool AddCat(Cat cat)
        {
            return _mergeSystem.AddCat(Board, cat);
        }

        public bool TryMerge(Point source, Point target)
        {
            return _mergeSystem.TryMerge(Board, source, target);
        }
    }
}
