namespace ChessBoardGUIApp
{
    partial class FrmChessBoard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlChessBoard = new Panel();
            lblChessBoard = new Label();
            cmbChessPiece = new ComboBox();
            cmbRow = new ComboBox();
            cmbColumn = new ComboBox();
            lblSelectRow = new Label();
            lblSelectColumn = new Label();
            cmbColorTheme = new ComboBox();
            SuspendLayout();
            // 
            // pnlChessBoard
            // 
            pnlChessBoard.Location = new Point(46, 189);
            pnlChessBoard.Name = "pnlChessBoard";
            pnlChessBoard.Size = new Size(500, 500);
            pnlChessBoard.TabIndex = 1;
            // 
            // lblChessBoard
            // 
            lblChessBoard.AutoSize = true;
            lblChessBoard.Location = new Point(12, 112);
            lblChessBoard.Name = "lblChessBoard";
            lblChessBoard.Size = new Size(234, 32);
            lblChessBoard.TabIndex = 2;
            lblChessBoard.Text = "Select a Chess Piece:";
            // 
            // cmbChessPiece
            // 
            cmbChessPiece.FormattingEnabled = true;
            cmbChessPiece.Items.AddRange(new object[] { "King", "", "Queen", "", "Bishop", "", "Knight", "", "Rook" });
            cmbChessPiece.Location = new Point(276, 112);
            cmbChessPiece.Name = "cmbChessPiece";
            cmbChessPiece.Size = new Size(242, 40);
            cmbChessPiece.TabIndex = 3;
            // 
            // cmbRow
            // 
            cmbRow.FormattingEnabled = true;
            cmbRow.Items.AddRange(new object[] { "0", "1", "2", "3", "4", "5", "6", "7" });
            cmbRow.Location = new Point(636, 294);
            cmbRow.Name = "cmbRow";
            cmbRow.Size = new Size(242, 40);
            cmbRow.TabIndex = 4;
            // 
            // cmbColumn
            // 
            cmbColumn.FormattingEnabled = true;
            cmbColumn.Items.AddRange(new object[] { "0", "1", "2", "3", "4", "5", "6", "7" });
            cmbColumn.Location = new Point(636, 462);
            cmbColumn.Name = "cmbColumn";
            cmbColumn.Size = new Size(242, 40);
            cmbColumn.TabIndex = 5;
            // 
            // lblSelectRow
            // 
            lblSelectRow.AutoSize = true;
            lblSelectRow.Location = new Point(636, 213);
            lblSelectRow.Name = "lblSelectRow";
            lblSelectRow.Size = new Size(141, 32);
            lblSelectRow.TabIndex = 6;
            lblSelectRow.Text = "Select Row: ";
            // 
            // lblSelectColumn
            // 
            lblSelectColumn.AutoSize = true;
            lblSelectColumn.Location = new Point(646, 403);
            lblSelectColumn.Name = "lblSelectColumn";
            lblSelectColumn.Size = new Size(174, 32);
            lblSelectColumn.TabIndex = 7;
            lblSelectColumn.Text = "Select Column:";
            // 
            // cmbColorTheme
            // 
            cmbColorTheme.FormattingEnabled = true;
            cmbColorTheme.Location = new Point(636, 587);
            cmbColorTheme.Name = "cmbColorTheme";
            cmbColorTheme.Size = new Size(242, 40);
            cmbColorTheme.TabIndex = 8;
            // 
            // FrmChessBoard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1900, 1314);
            Controls.Add(cmbColorTheme);
            Controls.Add(lblSelectColumn);
            Controls.Add(lblSelectRow);
            Controls.Add(cmbColumn);
            Controls.Add(cmbRow);
            Controls.Add(cmbChessPiece);
            Controls.Add(lblChessBoard);
            Controls.Add(pnlChessBoard);
            Name = "FrmChessBoard";
            Text = "Chess Board";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnlChessBoard;
        private Label lblChessBoard;
        private ComboBox cmbChessPiece;
        private ComboBox cmbRow;
        private ComboBox cmbColumn;
        private Label lblSelectRow;
        private Label lblSelectColumn;
        private ComboBox cmbColorTheme;
    }
}
