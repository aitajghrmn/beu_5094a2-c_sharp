using System.Data;

namespace HospitalSystem;

public class LabResultsForm : ListForm
{
    public LabResultsForm() : base("Analiz nəticələri")
    {
    }

    protected override DataTable GetData(string search)
    {
        return Database.Query("""
            SELECT l.Id,
                   l.TestDate AS "Analiz tarixi",
                   p.FullName AS "Xəstə",
                   l.TestName AS "Analiz",
                   l.Result AS "Nəticə",
                   IFNULL(l.Unit, '') AS "Vahid",
                   IFNULL(l.ReferenceRange, '') AS "Norma",
                   IFNULL(s.FullName, '-') AS "Həkim",
                   IFNULL(l.Notes, '') AS "Qeyd"
            FROM LabResults l
            JOIN Patients p ON p.Id = l.PatientId
            LEFT JOIN Staff s ON s.Id = l.DoctorId
            WHERE p.FullName LIKE @q OR l.TestName LIKE @q OR s.FullName LIKE @q
            ORDER BY l.TestDate DESC
            """,
            ("@q", Like(search)));
    }

    protected override bool AddRecord()
    {
        using var form = new LabEditForm();
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool EditRecord(int id)
    {
        using var form = new LabEditForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void DeleteRecord(int id)
    {
        Database.Execute("DELETE FROM LabResults WHERE Id = @id", ("@id", id));
    }
}
