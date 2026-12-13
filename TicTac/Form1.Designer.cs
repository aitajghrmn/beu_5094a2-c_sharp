namespace TicTac;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTurnTitle;
    private Label lblTurn;
    private Button btnNewGame;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTurnTitle = new Label();
        lblTurn = new Label();
        btnNewGame = new Button();
        SuspendLayout();

        lblTurnTitle.AutoSize = true;
        lblTurnTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTurnTitle.Location = new Point(108, 413);
        lblTurnTitle.Name = "lblTurnTitle";
        lblTurnTitle.Text = "Oyun növbəsi";

        lblTurn.AutoSize = true;
        lblTurn.Font = new Font("Segoe UI", 10F);
        lblTurn.Location = new Point(138, 437);
        lblTurn.Name = "lblTurn";
        lblTurn.Text = "X";

        btnNewGame.BackColor = Color.FromArgb(51, 51, 51);
        btnNewGame.FlatStyle = FlatStyle.Flat;
        btnNewGame.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNewGame.ForeColor = Color.White;
        btnNewGame.Location = new Point(317, 426);
        btnNewGame.Name = "btnNewGame";
        btnNewGame.Size = new Size(100, 40);
        btnNewGame.Text = "Yeni oyun";
        btnNewGame.UseVisualStyleBackColor = false;
        btnNewGame.Click += btnNewGame_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(507, 480);
        Controls.Add(btnNewGame);
        Controls.Add(lblTurn);
        Controls.Add(lblTurnTitle);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Tic-Tac";
        ResumeLayout(false);
        PerformLayout();
    }
}
