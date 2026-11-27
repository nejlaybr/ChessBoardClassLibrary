/*
 * Nejla Yber
 * CST-250
 * 11/29/2026
 * aCTIVITY 2
 */

namespace ChessBoardClassLibrary.Models
{
    public class BoardModel
    {
        // Class level properties
        // 'get' is public so other classes can read it, 
        // 'private set' ensure only this class can modifiy it.
        // This is an example of encapulation: internal details are hidden and controlled.
        public int Size { get; private set; }
        public CellModel[,] Grid { get; private set; }

        ///<summary>
        /// Parameterized Constructor for BoardModel
        /// </summary>
        /// <param name="size"></param>
        public BoardModel(int size)
        {
            // Initialize the propertirs for the mdel
            Size = size;
            Grid = new CellModel[size, size];

            // Create the board
            InitializeBoard();
        }
        ///<summary>
        /// Set up a new board
        /// Encapsulate this helper method by making the assess modofier private 
        /// so only the conctructor can access this method.
        /// </summary>
        private void InitializeBoard()
        {
            // Loop trought the rows of the grid            
            for (int row = 0; row < Size; row++)
            {
                // Loop through the columns
                for (int col = 0; col < Size; col++)
                {
                    // Set each index to a new CellModel
                    // using the row and column
                    Grid[row, col] = new CellModel(row, col);
                }
            }
        }
    }
}