using System.Data;

namespace HospitalSystem;

public class PatientsForm : ListForm
{
    public PatientsForm() : base("Xəstələr")
    {
        AddButton("Xəstə kartı", (_, _) => OpenCard());
    }

    protected override DataTable GetData(string search)
    {
        return Database.Query("""
            SELECT p.Id,
                   p.FullName AS "Ad, soyad",
                   p.FinCode AS "FİN kod",
                   p.BirthDate AS "Doğum tarixi",
                   p.Gender AS "Cins",
                   IFNULL(p.Phone, '') AS "Telefon",
                   IFNULL(p.BloodType, '') AS "Qan qrupu",
                   p.RegistrationDate AS "Qeydiyyat tarixi",
                   IFNULL((SELECT MAX(v.VisitDate) FROM Visits v WHERE v.PatientId = p.Id), '') AS "Son qəbul",
                   IFNULL((SELECT MAX(l.TestDate) FROM LabResults l WHERE l.PatientId = p.Id), '') AS "Son analiz"
            FROM Patients p
            WHERE p.FullName LIKE @q OR p.FinCode LIKE @q OR p.Phone LIKE @q
            ORDER BY p.FullName
            """,
            ("@q", Like(search)));
    }

    protected override bool AddRecord()
    {
        using var form = new PatientEditForm();
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool EditRecord(int id)
    {
        using var form = new PatientEditForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void DeleteRecord(int id)
    {
        Database.Execute("DELETE FROM Patients WHERE Id = @id", ("@id", id));
    }

    private void OpenCard()
    {
        var id = GetSelectedId();
        if (id == null)
        {
            ShowSelectWarning();
            return;
        }

        using var form = new PatientCardForm(id.Value);
        form.ShowDialog(this);
        RefreshData();
    }
}
