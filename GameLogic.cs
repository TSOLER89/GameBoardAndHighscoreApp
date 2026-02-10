using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GameBoardAndHighscoreApp
{
    // This class is responsible for the game logic, such as
    // creating the game board and handling game rules.
    public class GameLogic
    {
        // Method to create a empty game board with specified dimensions.
        public char[,] CreateBoard(int rows, int cols)
        {

            //behöver inte fylla brädet med något speciellt tecken,
            //kan använda default char värde som är '\0' eller använda '-'
            //för att göra det mer visuellt tydligt att det är tomt
            char[,] board = new char[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    board[i, j] = '-';
                }
            }
            return board;
        }


        //placera en pjäs på brädet
        //  Method to place a piece on the board at a specified location.
        public bool PlacePiece(char[,] board, int row, int col, char piece)
        {
            //antal rader och kolumner i brädet
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);

            // Kontrollera att raden och kolumnen är inom brädets gränser
            if (row < 0 || row >= rows || col < 0 || col >= cols)
            {
                Console.WriteLine("Invalid move: Out of bounds.");
                return false;
            }
            board[row, col] = piece;
            return true;
        }


        // Method to find the position of a specific piece on the board.
        // Returns the row and column of the piece,
        // 'or (-1, -1) if not found.
        public (int row, int col) FindPiece(char[,] board, char piece)
        {
            // Loop through the board to find the piece and return its position.
            for (int r = 0; r < board.GetLength(0); r++)
            {
                for (int c = 0; c < board.GetLength(1); c++)
                {
                    if (board[r, c] == piece)
                    {
                        return (r, c);
                    }
                }
            }
            return (-1, -1);
        }


        //skriv ut spelplanen
        //bygger rad för rad och lägger till i en lista,
        //sedan slår ihop allt till en sträng

        // Method to convert the game board to a string representation for display.
        public string BoardToString(char[,] board)
        {
            // Loop through the board and build a string representation of it.
            var lines = new List<string>();
            for (int r = 0; r < board.GetLength(0); r++)
            {
                var row = new List<char>();

                for (int c = 0; c < board.GetLength(1); c++)
                {
                    row.Add(board[r, c]);
                }
                lines.Add(string.Join(" ", row));

            }
            return string.Join("\n", lines);
        }


        //sortera highscores i fallande ordning
        //Array.Sort STIGANDE
        //Array.Reverse FALLANDE
        public int[] SortHighscores(int[] scores)
            {
            // Create a copy of the scores array to avoid modifying the original.
            int[] copy = new int[scores.Length];
            Array.Copy(scores, copy, scores.Length);

            Array.Sort(copy);
            Array.Reverse(copy);

            return copy;
        }


        //Hitta spelarens rank baserat på poängen i det sorterade highscore-arrayet.
        public int FindRank(int[] stortedScores, int playScore)
        {
            int index = Array.IndexOf(stortedScores, playScore);
            if (index == -1)
                return -1; // Score not found in the array.
            {
                return index + 1; // If score is not found, it is ranked after all existing scores.
            }
        }

        // Hitta alla poäng som är över en viss tröskel.
        public int[] GetScoresAbove(int[] scores, int threshold)
                    {

            // Use Array.FindAll to filter scores
            // that are greater than or equal to the threshold.
            return Array.FindAll(scores, s => s >= threshold);
        }


        // Beräkna minsta, största och genomsnittliga poängen i en array av scores.
        public (int min,int max, double average) CalculateStats(int[]scores)
        {
            int min = scores[0];
            int max = scores[0];
            int sum = 0;

            // Loop through the scores to find the minimum, maximum,
            // and sum for average calculation.
            foreach (int score in scores)
            {
                if (score < min)
                    min = score;
                if (score > max)
                    max = score;
                sum += score;
            }
            return (min, max, (double)sum / scores.Length);
        }



    }
}
    

