namespace HospitalSystem;

public class MainForm : Form
{
    private static readonly Color Primary = Color.FromArgb(0, 105, 92);

    private readonly Label patientsStat;
    private readonly Label staffStat;
    private readonly Label doctorsStat;
    private readonly Label todayStat;

    public MainForm()
    {
        Text = "Xəstəxana İdarəetmə Sistemi";
        Size = new Size(1000, 650);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);

        var header = new Label
        {
            Text = "Xəstəxana İdarəetmə Sistemi",
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = Primary,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var statsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 72,
            Padding = new Padding(10, 8, 10, 4),
            WrapContents = false
        };
        patientsStat = AddStat(statsPanel, "Qeydiyyatdakı xəstələr");
        staffStat = AddStat(statsPanel, "Bütün işçilər");
        doctorsStat = AddStat(statsPanel, "Həkimlər");
        todayStat = AddStat(statsPanel, "Bu günkü qəbullar");

        var staffGroup = new GroupBox
        {
            Text = "İşçilər bölməsi",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Margin = new Padding(12)
        };
        var staffButtons = CreateButtonPanel();
        AddMenuButton(staffButtons, "Bütün işçilər", () => OpenForm(new StaffForm()));
        AddMenuButton(staffButtons, "Həkimlər", () => OpenForm(new StaffForm("Həkim")));
        AddMenuButton(staffButtons, "Yeni işçi əlavə et", () => OpenForm(new StaffEditForm()));
        staffGroup.Controls.Add(staffButtons);

        var patientGroup = new GroupBox
        {
            Text = "Xəstələr bölməsi",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Margin = new Padding(12)
        };
        var patientButtons = CreateButtonPanel();
        AddMenuButton(patientButtons, "Xəstələrin siyahısı və kartları", () => OpenForm(new PatientsForm()));
        AddMenuButton(patientButtons, "Yeni xəstənin qeydiyyatı", () => OpenForm(new PatientEditForm()));
        AddMenuButton(patientButtons, "Qəbullar və müayinələr", () => OpenForm(new VisitsForm()));
        AddMenuButton(patientButtons, "Analiz nəticələri", () => OpenForm(new LabResultsForm()));
        patientGroup.Controls.Add(patientButtons);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        content.Controls.Add(staffGroup, 0, 0);
        content.Controls.Add(patientGroup, 1, 0);

        Controls.Add(content);
        Controls.Add(statsPanel);
        Controls.Add(header);

        Activated += (_, _) => RefreshStats();
    }

    private static Label AddStat(FlowLayoutPanel parent, string caption)
    {
        var card = new Panel
        {
            Width = 225,
            Height = 54,
            Margin = new Padding(8, 2, 8, 2),
            BackColor = Color.FromArgb(232, 245, 243)
        };

        var value = new Label
        {
            Text = "0",
            Dock = DockStyle.Left,
            Width = 70,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Primary,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var title = new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(title);
        card.Controls.Add(value);
        parent.Controls.Add(card);
        return value;
    }

    private static FlowLayoutPanel CreateButtonPanel()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(20, 24, 20, 10)
        };
    }

    private static void AddMenuButton(FlowLayoutPanel parent, string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            Width = 380,
            Height = 56,
            Margin = new Padding(6),
            FlatStyle = FlatStyle.Flat,
            BackColor = Primary,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11F, FontStyle.Regular)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
    }

    private void OpenForm(Form form)
    {
        using (form)
        {
            form.ShowDialog(this);
        }
        RefreshStats();
    }

    private void RefreshStats()
    {
        patientsStat.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM Patients")) ?? "0";
        staffStat.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM Staff")) ?? "0";
        doctorsStat.Text = Convert.ToString(Database.Scalar("SELECT COUNT(*) FROM Staff WHERE Position = 'Həkim'")) ?? "0";
        todayStat.Text = Convert.ToString(Database.Scalar(
            "SELECT COUNT(*) FROM Visits WHERE VisitDate LIKE @d",
            ("@d", Util.FormatDate(DateTime.Today) + "%"))) ?? "0";
    }
}
