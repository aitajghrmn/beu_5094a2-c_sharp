using System.Data;

namespace HospitalSystem;

public class VisitsForm : ListForm
{
    public VisitsForm() : base("Qəbullar və müayinələr")
    {
    }

    protected override DataTable GetData(string search)
    {
        return Database.Query("""
            SELECT v.Id,
                   v.VisitDate AS "Qəbul tarixi",
                   p.FullName AS "Xəstə",
                   IFNULL(s.FullName, '-') AS "Həkim",
                   IFNULL(v.Complaint, '') AS "Şikayət",
                   IFNULL(v.Diagnosis, '') AS "Diaqnoz",
                   IFNULL(v.Treatment, '') AS "Müalicə"
            FROM Visits v
            JOIN Patients p ON p.Id = v.PatientId
            LEFT JOIN Staff s ON s.Id = v.DoctorId
            WHERE p.FullName LIKE @q OR s.FullName LIKE @q OR v.Diagnosis LIKE @q OR v.Complaint LIKE @q
            ORDER BY v.VisitDate DESC
            """,
            ("@q", Like(search)));
    }

    protected override bool AddRecord()
    {
        using var form = new VisitEditForm();
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool EditRecord(int id)
    {
        using var form = new VisitEditForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void DeleteRecord(int id)
    {
        Database.Execute("DELETE FROM Visits WHERE Id = @id", ("@id", id));
    }
}
