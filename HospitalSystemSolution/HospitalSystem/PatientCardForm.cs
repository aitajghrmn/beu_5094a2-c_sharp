using System.Data;

namespace HospitalSystem;

public class PatientCardForm : Form
{
    public PatientCardForm(int patientId)
    {
        Text = "Xəstə kartı";
        Size = new Size(1000, 620);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10F);

        var infoLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 120,
            Padding = new Padding(14),
            BackColor = Color.FromArgb(232, 245, 243),
            Font = new Font("Segoe UI", 11F)
        };

        var patient = Database.Query("SELECT * FROM Patients WHERE Id = @id", ("@id", patientId));
        if (patient.Rows.Count > 0)
        {
            var row = patient.Rows[0];
            infoLabel.Text =
                $"{Util.Str(row, "FullName")}   (FİN: {Util.Str(row, "FinCode")})\n" +
                $"Doğum tarixi: {Util.Str(row, "BirthDate")}    Cins: {Util.Str(row, "Gender")}    Qan qrupu: {Util.Str(row, "BloodType")}\n" +
                $"Telefon: {Util.Str(row, "Phone")}    Ünvan: {Util.Str(row, "Address")}\n" +
                $"Qeydiyyat tarixi: {Util.Str(row, "RegistrationDate")}";
        }

        var visits = Database.Query("""
            SELECT v.VisitDate AS "Qəbul tarixi",
                   IFNULL(s.FullName, '-') AS "Həkim",
                   IFNULL(v.Complaint, '') AS "Şikayət",
                   IFNULL(v.Diagnosis, '') AS "Diaqnoz",
                   IFNULL(v.Treatment, '') AS "Müalicə"
            FROM Visits v
            LEFT JOIN Staff s ON s.Id = v.DoctorId
            WHERE v.PatientId = @id
            ORDER BY v.VisitDate DESC
            """, ("@id", patientId));

        var labs = Database.Query("""
            SELECT l.TestDate AS "Analiz tarixi",
                   l.TestName AS "Analiz",
                   l.Result AS "Nəticə",
                   IFNULL(l.Unit, '') AS "Vahid",
                   IFNULL(l.ReferenceRange, '') AS "Norma",
                   IFNULL(s.FullName, '-') AS "Həkim",
                   IFNULL(l.Notes, '') AS "Qeyd"
            FROM LabResults l
            LEFT JOIN Staff s ON s.Id = l.DoctorId
            WHERE l.PatientId = @id
            ORDER BY l.TestDate DESC
            """, ("@id", patientId));

        var visitsPage = new TabPage($"Qəbullar ({visits.Rows.Count})");
        visitsPage.Controls.Add(CreateGrid(visits));

        var labsPage = new TabPage($"Analiz nəticələri ({labs.Rows.Count})");
        labsPage.Controls.Add(CreateGrid(labs));

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(visitsPage);
        tabs.TabPages.Add(labsPage);

        Controls.Add(tabs);
        Controls.Add(infoLabel);
    }

    private static DataGridView CreateGrid(DataTable data)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            BackgroundColor = Color.White,
            DataSource = data
        };
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        return grid;
    }
}
