/* Nejla Yber
 * CST-250
 * 11/29/2026
 * aCTIVITY 2
 */

using ChessBoardClassLibrary.Models;
using ChessBoardClassLibrary.Services.BusinessLogicLayer;

namespace ChessBoardGUIApp
{
    public partial class FrmChessBoard : Form
    {
        // Create the board and business logic objects
        private BoardModel _board;
        private BoardLogic _boardLogic;

        // Create a 2D array of buttons for the chess board
        private Button[,] _buttons;

        /// <summary>
        /// Default constructor dor FrmChessBoard
        /// </summary>
        public FrmChessBoard()
        {
            InitializeComponent();

            // Initialize the board with a size of 8
            _board = new BoardModel(8);

            // Initialize the business logic
            _boardLogic = new BoardLogic();

            // Initialize the button array
            _buttons = new Button[8, 8];

            // Set up the panel with buttons
            SetUpButtons();
            // Add row numbers to the row combo box
            for (int i = 0; i < 8; i++)
            {
                cmbRow.Items.Add(i);
            }

            // Add column numbers to the column combo box
            for (int i = 0; i < 8; i++)
            {
                cmbColumn.Items.Add(i);
            }
            // Add chess pieces to the combo box
            cmbChessPiece.Items.AddRange(new string[]
            {
                "Knight",
                "Rook",
                "Bishop",
                "Queen",
                "King"
            });
            // Add color themes
            cmbColorTheme.Items.AddRange(new string[]
            {
    "Classic",
    "Cool Colors",
    "Warm Colors",
    "Pastel",
    "Nature",
    "Neon"
            });

            // Set the default selections
            cmbChessPiece.SelectedIndex = -1;
            cmbColorTheme.SelectedIndex = 0;

            // Connect the color theme event
            cmbColorTheme.SelectedIndexChanged += cmbColorTheme_SelectedIndexChanged;
        }
        /// <summary>
        /// Populate the cpanel control with buttons
        /// </summary>
        private void SetUpButtons()
        {
            // Declare and initialize
            // Calculate the size of each button based on
            // the panel width and the number of buttons needed
            int buttonSize = pnlChessBoard.Width / _board.Size;

            // Set the panel to be square
            pnlChessBoard.Height = pnlChessBoard.Width;

            // Use nested for loops to loop through the board's Grid
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    // Set up each individual button
                    // Create a new button in the 2D array
                    _buttons[row, col] = new Button();

                    // Get the current button
                    Button button = _buttons[row, col];

                    // Set the size for the button
                    button.Width = buttonSize;
                    button.Height = buttonSize;

                    // Set the location of the button
                    // using the left and top sides
                    button.Left = col * buttonSize;
                    button.Top = row * buttonSize;

                    // Attach a click event handler to the button
                    button.Click += BtnSquareClickEH;

                    // Store the location of the button in the
                    // Tag property using a Point object
                    button.Tag = new Point(row, col);

                    // Set the text for the button
                    button.Text = $"{row}, {col}";

                    // Add the button to the panel's controls
                    pnlChessBoard.Controls.Add(_buttons[row, col]);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Update the text for each button based on the board.
        /// </summary>
        private void UpdateButtons()
        {
            // Loop through each cell in the board
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    if (_board.Grid[row, col].PieceOccupyingCell != "")
                    {
                        string piece = _board.Grid[row, col].PieceOccupyingCell;

                        _buttons[row, col].Text = piece;

                        switch (piece)
                        {
                            case "K":
                                _buttons[row, col].ForeColor = Color.Red;
                                break;
                            case "Q":
                                _buttons[row, col].ForeColor = Color.Blue;
                                break;
                            case "B":
                                _buttons[row, col].ForeColor = Color.Green;
                                break;
                            case "N":
                                _buttons[row, col].ForeColor = Color.Purple;
                                break;
                            case "R":
                                _buttons[row, col].ForeColor = Color.Orange;
                                break;
                        }
                    }
                    else if (_board.Grid[row, col].IsLegalNextMove)
                    {
                        _buttons[row, col].Text = "•";
                        _buttons[row, col].ForeColor = Color.Black;
                    }
                    else
                    {
                        _buttons[row, col].Text = "";
                        _buttons[row, col].ForeColor = Color.Black;
                    }
                }
            }
        }

        // Handle clicks on chess board buttons
        private void BtnSquareClickEH(object sender, EventArgs e)
        {
            // Get the clicked button
            Button button = (Button)sender;

            // Get the row and column
            Point position = (Point)button.Tag;

            int row = position.X;
            int col = position.Y;

            // Check if the selected cell is inside the board
            if (row < 0 || row >= _board.Size ||
                col < 0 || col >= _board.Size)
            {
                MessageBox.Show("Please select a valid square.");
                return;
            }

            // Get the selected chess piece
            string piece = cmbChessPiece.Text;

            // Check if a chess piece was selected
            if (string.IsNullOrEmpty(piece))
            {
                MessageBox.Show("Please select a chess piece.");
                return;
            }

            // Show the selected square
            MessageBox.Show($"You clicked on row {row} and column {col}");

            // Calculate legal moves
            _board = _boardLogic.MarkLegalMoves(
                _board, _board.Grid[row, col], piece);

            // Update the buttons
            UpdateButtons();
        }

        // Change colors when a theme is selected
        private void cmbColorTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbColorTheme.SelectedItem == null)
                return;

            Color lightColor = Color.White;
            Color darkColor = Color.Gray;

            // Choose colors based on the selected theme
            switch (cmbColorTheme.SelectedItem.ToString())
            {
                case "Classic":
                    lightColor = Color.Beige;
                    darkColor = Color.SaddleBrown;
                    break;

                case "Cool Colors":
                    lightColor = Color.LightBlue;
                    darkColor = Color.SteelBlue;
                    break;

                case "Warm Colors":
                    lightColor = Color.MistyRose;
                    darkColor = Color.IndianRed;
                    break;

                case "Pastel":
                    lightColor = Color.Lavender;
                    darkColor = Color.Thistle;
                    break;

                case "Nature":
                    lightColor = Color.Honeydew;
                    darkColor = Color.ForestGreen;
                    break;

                case "Neon":
                    lightColor = Color.Black;
                    darkColor = Color.Lime;
                    break;
            }

            // Apply colors to the chessboard
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    if ((row + col) % 2 == 0)
                        _buttons[row, col].BackColor = lightColor;
                    else
                        _buttons[row, col].BackColor = darkColor;
                }
            }
        }
    }
}  
    
        