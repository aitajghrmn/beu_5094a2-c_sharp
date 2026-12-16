using System.Data;

namespace HospitalSystem;

public abstract class ListForm : Form
{
    protected readonly DataGridView Grid = new();
    protected readonly TextBox SearchBox = new();
    protected readonly FlowLayoutPanel TopPanel = new();

    protected ListForm(string title)
    {
        Text = title;
        Size = new Size(1150, 620);
        MinimumSize = new Size(800, 400);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10F);

        Grid.Dock = DockStyle.Fill;
        Grid.ReadOnly = true;
        Grid.AllowUserToAddRows = false;
        Grid.AllowUserToDeleteRows = false;
        Grid.MultiSelect = false;
        Grid.RowHeadersVisible = false;
        Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Grid.BackgroundColor = Color.White;
        Grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                EditSelected();
            }
        };

        TopPanel.Dock = DockStyle.Top;
        TopPanel.Height = 58;
        TopPanel.Padding = new Padding(8);
        TopPanel.WrapContents = false;

        var searchLabel = new Label
        {
            Text = "Axtar:",
            AutoSize = true,
            Margin = new Padding(3, 9, 3, 0)
        };

        SearchBox.Width = 240;
        SearchBox.PlaceholderText = "Axtarış sözü...";
        SearchBox.Margin = new Padding(3, 6, 16, 0);
        SearchBox.TextChanged += (_, _) => RefreshData();

        TopPanel.Controls.Add(searchLabel);
        TopPanel.Controls.Add(SearchBox);

        AddButton("Əlavə et", (_, _) => AddNew());
        AddButton("Redaktə et", (_, _) => EditSelected());
        AddButton("Sil", (_, _) => DeleteSelected());
        AddButton("Yenilə", (_, _) => RefreshData());

        Controls.Add(Grid);
        Controls.Add(TopPanel);

        Load += (_, _) => RefreshData();
    }

    protected abstract DataTable GetData(string search);

    protected abstract bool AddRecord();

    protected abstract bool EditRecord(int id);

    protected abstract void DeleteRecord(int id);

    protected static string Like(string search)
    {
        return "%" + search + "%";
    }

    protected Button AddButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text,
            Width = 140,
            Height = 34,
            Margin = new Padding(4, 0, 4, 0)
        };
        button.Click += handler;
        TopPanel.Controls.Add(button);
        return button;
    }

    protected int? GetSelectedId()
    {
        if (Grid.CurrentRow?.DataBoundItem is DataRowView row)
        {
            return Convert.ToInt32(row["Id"]);
        }
        return null;
    }

    protected void ShowSelectWarning()
    {
        MessageBox.Show("Zəhmət olmasa siyahıdan bir sətir seçin.", "Diqqət",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected void RefreshData()
    {
        Grid.DataSource = GetData(SearchBox.Text.Trim());
        if (Grid.Columns.Contains("Id"))
        {
            Grid.Columns["Id"]!.Visible = false;
        }
    }

    private void AddNew()
    {
        if (AddRecord())
        {
            RefreshData();
        }
    }

    private void EditSelected()
    {
        var id = GetSelectedId();
        if (id == null)
        {
            ShowSelectWarning();
            return;
        }

        if (EditRecord(id.Value))
        {
            RefreshData();
        }
    }

    private void DeleteSelected()
    {
        var id = GetSelectedId();
        if (id == null)
        {
            ShowSelectWarning();
            return;
        }

        var answer = MessageBox.Show("Seçilmiş qeyd silinsin?", "Təsdiq",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            DeleteRecord(id.Value);
            RefreshData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
