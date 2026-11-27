/*
 * Nejla Yber
 * CST-250
 * 11/29/2026
 * aCTIVITY 2
 */

//---------------------------------------------------------------------------------
// Start of Main Method
//--------------------------------------------------------------------------------- 

// Print a welcome message for the user
using ChessBoardClassLibrary.Models;
using ChessBoardClassLibrary.Services.BusinessLogicLayer;

// Print a welcome message for the user
Console.WriteLine("Hello, Chess Players!");
string piece = "";
Tuple<int, int> result;

// Create a new chess board
BoardModel board = new BoardModel(8);

// Create an instance of the BoardLogic class
BoardLogic boardLogic = new BoardLogic();

// Show the empty board
Utility.PrintBoard(board);

// Prompt the user for the location of the chess piece
while (true)
{
    // Prompt the user for the type of chess piece
    Console.Write("Enter the type of piece (Knight, Rook, Bishop, Queen, King): ");
    piece = Console.ReadLine();

    if (piece == "Knight" || piece == "Rook" ||
        piece == "Bishop" || piece == "Queen" ||
        piece == "King")
    {
        break;
    }

    Console.WriteLine("Invalid chess piece. Please try again.");
}

// Prompt the user for the location of the chesspiece
result = Utility.GetRowAndCol();

// Mark the legal moves based on the input
board = boardLogic.MarkLegalMoves(board, board.Grid[result.Item1, result.Item2], piece);
// Print out the new chess board
Utility.PrintBoard(board);

//---------------------------------------------------------------------------------
// End of Main Method
//---------------------------------------------------------------------------------


//---------------------------------------------------------------------------------
// Define a utility class
//---------------------------------------------------------------------------------
public static class Utility
{
    /// <summary>
    /// Print the given board to the console
    /// </summary>
    /// <param name="board"></param>
    internal static void PrintBoard(BoardModel board)
    {
        // Print the column headers
        Console.Write("   ");
        for (int col = 0; col < board.Size; col++)
        {
            Console.Write($" {col}  ");
        }
        Console.WriteLine();

        // Print the top border
        Console.Write("  +");
        for (int col = 0; col < board.Size; col++)
        {
            Console.Write("---+");
        }
        Console.WriteLine();

        // Loop through the rows of the board
        for (int row = 0; row < board.Size; row++)
        {
            // Print the row number
            Console.Write($"{row} |");

            // Loop through the columns of the board
            for (int col = 0; col < board.Size; col++)
            {
                // Get the current cell from the board
                var cell = board.Grid[row, col];

                // Print the piece, legal move, or an empty cell
                string display = !string.IsNullOrEmpty(cell.PieceOccupyingCell)
                    ? cell.PieceOccupyingCell
                    : cell.IsLegalNextMove ? "*" : ".";

                Console.Write($" {display} |");
            }

            Console.WriteLine();

            // Print the border after each row
            Console.Write("  +");
            for (int col = 0; col < board.Size; col++)
            {
                Console.Write("---+");
            }
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Get the row and column for the piece
    /// </summary>
    /// <returns></returns>
    internal static Tuple<int, int> GetRowAndCol()
    {
        int row;
        int col;
        // Get a vaild row from the user
        while (true)
        {
            Console.Write("Enter the row number (0-7): ");

            if (int.TryParse(Console.ReadLine(), out row) && row >= 0 && row < 8)
            {
                break;
            }

            Console.WriteLine("Invalid row. Please enter a number from 0 to 7.");
        }

        // Get a valid column from the user
        while (true)
        {
            Console.Write("Enter the column number (0-7): ");

            if (int.TryParse(Console.ReadLine(), out col) && col >= 0 && col < 8)
            {
                break;
            }

            Console.WriteLine("Invalid column. Please enter a number from 0 to 7.");
        }

        // Return the data
        return Tuple.Create(row, col);
    }
}
