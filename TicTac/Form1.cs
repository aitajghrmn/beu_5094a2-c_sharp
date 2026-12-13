namespace TicTac;

public partial class Form1 : Form
{
    private readonly Button[] cells = new Button[9];
    private bool xTurn = true;
    private bool gameOver;
    private int moves;

    private static readonly int[][] winLines =
    {
        new[] { 0, 1, 2 },
        new[] { 3, 4, 5 },
        new[] { 6, 7, 8 },
        new[] { 0, 3, 6 },
        new[] { 1, 4, 7 },
        new[] { 2, 5, 8 },
        new[] { 0, 4, 8 },
        new[] { 2, 4, 6 }
    };

    public Form1()
    {
        InitializeComponent();
        CreateBoard();
        StartNewGame();
    }

    private void CreateBoard()
    {
        for (int i = 0; i < 9; i++)
        {
            int row = i / 3;
            int col = i % 3;

            Button cell = new Button();
            cell.Size = new Size(100, 100);
            cell.Location = new Point(105 + col * 106, 82 + row * 106);
            cell.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            cell.BackColor = Color.White;
            cell.UseVisualStyleBackColor = false;
            cell.TabStop = false;
            cell.Click += Cell_Click;

            cells[i] = cell;
            Controls.Add(cell);
        }
    }

    private void StartNewGame()
    {
        foreach (Button cell in cells)
        {
            cell.Text = "";
            cell.BackColor = Color.White;
        }

        xTurn = true;
        gameOver = false;
        moves = 0;
        lblTurn.Text = "X";
    }

    private void Cell_Click(object? sender, EventArgs e)
    {
        if (gameOver || sender is not Button cell || cell.Text != "")
        {
            return;
        }

        cell.Text = xTurn ? "X" : "O";
        moves++;

        int[]? winner = FindWinnerLine();

        if (winner != null)
        {
            gameOver = true;

            foreach (int index in winner)
            {
                cells[index].BackColor = Color.Aqua;
            }

            Refresh();
            MessageBox.Show(cell.Text + " qalib", "");
            return;
        }

        if (moves == 9)
        {
            gameOver = true;
            MessageBox.Show("Heç-heçə", "");
            return;
        }

        xTurn = !xTurn;
        lblTurn.Text = xTurn ? "X" : "O";
    }

    private int[]? FindWinnerLine()
    {
        foreach (int[] line in winLines)
        {
            string a = cells[line[0]].Text;
            string b = cells[line[1]].Text;
            string c = cells[line[2]].Text;

            if (a != "" && a == b && b == c)
            {
                return line;
            }
        }

        return null;
    }

    private void btnNewGame_Click(object? sender, EventArgs e)
    {
        StartNewGame();
    }
}
