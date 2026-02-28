namespace TicTacToe.Patterns.Strategy
{
    using TicTacToe.Models;

    /// <summary>
    /// Strategy Pattern: Interface for AI move calculation
    /// </summary>
    public interface IAiStrategy
    {
        string Name { get; }
        Difficulty Level { get; }
        Position GetMove(Board board, CellState aiMark);
    }

    /// <summary>
    /// Easy AI: makes random moves
    /// </summary>
    public class EasyAiStrategy : IAiStrategy
    {
        private readonly Random _random = new();

        public string Name => "Easy AI";
        public Difficulty Level => Difficulty.Easy;

        public Position GetMove(Board board, CellState aiMark)
        {
            var empty = board.GetEmptyPositions();
            if (empty.Count == 0)
                throw new InvalidOperationException("No empty positions on the board.");

            return empty[_random.Next(empty.Count)];
        }
    }

    /// <summary>
    /// Medium AI: blocks winning moves and takes winning opportunities, otherwise random
    /// </summary>
    public class MediumAiStrategy : IAiStrategy
    {
        private readonly Random _random = new();

        public string Name => "Medium AI";
        public Difficulty Level => Difficulty.Medium;

        public Position GetMove(Board board, CellState aiMark)
        {
            var opponentMark = aiMark == CellState.X ? CellState.O : CellState.X;
            var empty = board.GetEmptyPositions();

            if (empty.Count == 0)
                throw new InvalidOperationException("No empty positions on the board.");

            // Try to win
            var winMove = FindWinningMove(board, aiMark, empty);
            if (winMove.HasValue)
                return winMove.Value;

            // Block opponent's win
            var blockMove = FindWinningMove(board, opponentMark, empty);
            if (blockMove.HasValue)
                return blockMove.Value;

            // Take center if available
            var center = new Position(board.Size / 2, board.Size / 2);
            if (board.IsCellEmpty(center))
                return center;

            // Random move
            return empty[_random.Next(empty.Count)];
        }

        private Position? FindWinningMove(Board board, CellState mark, List<Position> emptyPositions)
        {
            foreach (var pos in emptyPositions)
            {
                var testBoard = board.Clone();
                testBoard.SetCell(pos, mark);
                var result = testBoard.CheckResult();

                if ((mark == CellState.X && result == GameResult.XWins) ||
                    (mark == CellState.O && result == GameResult.OWins))
                {
                    return pos;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// Hard AI: uses Minimax algorithm for optimal play
    /// </summary>
    public class HardAiStrategy : IAiStrategy
    {
        public string Name => "Hard AI (Minimax)";
        public Difficulty Level => Difficulty.Hard;

        public Position GetMove(Board board, CellState aiMark)
        {
            var empty = board.GetEmptyPositions();
            if (empty.Count == 0)
                throw new InvalidOperationException("No empty positions on the board.");

            int bestScore = int.MinValue;
            Position bestMove = empty[0];

            foreach (var pos in empty)
            {
                var testBoard = board.Clone();
                testBoard.SetCell(pos, aiMark);
                int score = Minimax(testBoard, 0, false, aiMark, int.MinValue, int.MaxValue);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = pos;
                }
            }

            return bestMove;
        }

        private int Minimax(Board board, int depth, bool isMaximizing, CellState aiMark, int alpha, int beta)
        {
            var opponentMark = aiMark == CellState.X ? CellState.O : CellState.X;
            var result = board.CheckResult();

            // Terminal states
            if (result == GameResult.XWins)
                return aiMark == CellState.X ? 10 - depth : depth - 10;
            if (result == GameResult.OWins)
                return aiMark == CellState.O ? 10 - depth : depth - 10;
            if (result == GameResult.Draw)
                return 0;

            var empty = board.GetEmptyPositions();

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                foreach (var pos in empty)
                {
                    var testBoard = board.Clone();
                    testBoard.SetCell(pos, aiMark);
                    int eval = Minimax(testBoard, depth + 1, false, aiMark, alpha, beta);
                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha)
                        break; // Alpha-beta pruning
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var pos in empty)
                {
                    var testBoard = board.Clone();
                    testBoard.SetCell(pos, opponentMark);
                    int eval = Minimax(testBoard, depth + 1, true, aiMark, alpha, beta);
                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha)
                        break; // Alpha-beta pruning
                }
                return minEval;
            }
        }
    }
}
