using System;


namespace GameBoardAndHighscoreApp
{
     public class Program
    {
        static void Main()
        {
            GameLogic logic = new GameLogic();
            // Create a game board

            //Del A
            char[,] board = logic.CreateBoard(3, 4);
            logic.PlacePiece(board, 1, 1, 'O');


            Console.WriteLine("SpelPlan:");
            Console.WriteLine(logic.BoardToString(board));

            var pos = logic.FindPiece(board, 'O');
            Console.WriteLine($"Positionen för 'O' är: ({pos.row}, {pos.col})");

            //Del B
            int[] scores = { 1500, 3000, 2500, 4000, 3500 };

            int[] sorted = logic.SortHighscores(scores);
            Console.WriteLine($"\nSorterad: [{string.Join(", ", sorted)}]");
            Console.WriteLine($"Rank för 3200: {logic.FindRank(sorted, 3200)}");

            var stats = logic.CalculateStats(scores);
            Console.WriteLine($"Stats: Min= {stats.min}, Max: {stats.max}, Genomsnitt: {stats.average:F1}");
        }
    }
}
