
/*
 * Nejla Yber
 * CST-250
 * 11/29/2026
 * aCTIVITY 2
 */

namespace ChessBoardClassLibrary.Models
{
    public class CellModel
    {
        // Class level properties with public getters and private setters.
        // This is an example of encapusulation: external code can read the value, 
        // but only this class can midify them.
        public int Row { get; private set; }
        public int Column { get; private set; } 

        // These properties need to be both readable and writeable from outside the model, 
        // so we use public getters and setters. This s appropriate for properties 
        // where external components (e.g, the board logic) are responsible for updateing them.
        public string PieceOccupyingCell { get; set; } = string.Empty;
        public bool IsLegalNextMove { get; set; } = false;

        ///<summary>
        /// Parameterized Contructor for cell model class
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
     
        public CellModel(int row, int column)
        {
            Row = row;
            Column = column;
            // Set default values for teh other properties
            PieceOccupyingCell = "";
            IsLegalNextMove = false;    
        }

    }
}
