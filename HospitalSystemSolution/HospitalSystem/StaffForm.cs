using System.Data;

namespace HospitalSystem;

public class StaffForm : ListForm
{
    private readonly string? positionFilter;

    public StaffForm(string? positionFilter = null)
        : base(positionFilter == null ? "İşçilər" : "Həkimlər")
    {
        this.positionFilter = positionFilter;
    }

    protected override DataTable GetData(string search)
    {
        return Database.Query("""
            SELECT s.Id,
                   s.FullName AS "Ad, soyad",
                   s.Position AS "Vəzifə",
                   IFNULL(d.Name, '') AS "Şöbə",
                   IFNULL(s.Specialty, '') AS "İxtisas",
                   IFNULL(s.Phone, '') AS "Telefon",
                   IFNULL(s.Email, '') AS "E-poçt",
                   s.HireDate AS "İşə qəbul tarixi",
                   s.Salary AS "Maaş (AZN)"
            FROM Staff s
            LEFT JOIN Departments d ON d.Id = s.DepartmentId
            WHERE (s.FullName LIKE @q OR s.Position LIKE @q OR s.Specialty LIKE @q OR d.Name LIKE @q)
              AND (@position IS NULL OR s.Position = @position)
            ORDER BY s.FullName
            """,
            ("@q", Like(search)),
            ("@position", positionFilter));
    }

    protected override bool AddRecord()
    {
        using var form = new StaffEditForm(null, positionFilter);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool EditRecord(int id)
    {
        using var form = new StaffEditForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void DeleteRecord(int id)
    {
        Database.Execute("DELETE FROM Staff WHERE Id = @id", ("@id", id));
    }
}
