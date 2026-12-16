using Microsoft.Data.Sqlite;

namespace HospitalSystem;

public class PatientEditForm : EditForm
{
    private readonly int? currentId;
    private readonly TextBox fullNameBox;
    private readonly TextBox finBox;
    private readonly DateTimePicker birthDatePicker;
    private readonly ComboBox genderBox;
    private readonly TextBox phoneBox;
    private readonly TextBox addressBox;
    private readonly ComboBox bloodTypeBox;
    private readonly DateTimePicker registrationPicker;

    public PatientEditForm(int? patientId = null)
        : base(patientId == null ? "Yeni xəstənin qeydiyyatı" : "Xəstə məlumatlarını redaktə et")
    {
        currentId = patientId;

        fullNameBox = AddRow("Ad, soyad, ata adı:", new TextBox());
        finBox = AddRow("FİN kod:", new TextBox { MaxLength = 7 });
        birthDatePicker = AddRow("Doğum tarixi:", new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            MaxDate = DateTime.Today,
            Value = new DateTime(1990, 1, 1)
        });
        genderBox = AddRow("Cins:", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        genderBox.Items.AddRange(new object[] { "Kişi", "Qadın" });
        genderBox.SelectedIndex = 0;
        phoneBox = AddRow("Telefon:", new TextBox());
        addressBox = AddRow("Ünvan:", new TextBox());
        bloodTypeBox = AddRow("Qan qrupu:", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        bloodTypeBox.Items.AddRange(new object[] { "0+", "0-", "A+", "A-", "B+", "B-", "AB+", "AB-" });
        bloodTypeBox.SelectedIndex = 0;
        registrationPicker = AddRow("Qeydiyyat tarixi:", new DateTimePicker
        {
            Format = DateTimePickerFormat.Short
        });

        if (patientId != null)
        {
            LoadPatient(patientId.Value);
        }
    }

    private void LoadPatient(int id)
    {
        var table = Database.Query("SELECT * FROM Patients WHERE Id = @id", ("@id", id));
        if (table.Rows.Count == 0)
        {
            return;
        }

        var row = table.Rows[0];
        fullNameBox.Text = Util.Str(row, "FullName");
        finBox.Text = Util.Str(row, "FinCode");
        birthDatePicker.Value = Util.ParseDate(Util.Str(row, "BirthDate"));
        genderBox.SelectedItem = Util.Str(row, "Gender");
        phoneBox.Text = Util.Str(row, "Phone");
        addressBox.Text = Util.Str(row, "Address");
        bloodTypeBox.SelectedItem = Util.Str(row, "BloodType");
        registrationPicker.Value = Util.ParseDate(Util.Str(row, "RegistrationDate"));
    }

    protected override bool TrySave()
    {
        var fullName = fullNameBox.Text.Trim();
        var fin = finBox.Text.Trim().ToUpperInvariant();

        if (fullName.Length == 0)
        {
            ShowError("Ad, soyad daxil edilməlidir.");
            return false;
        }

        if (fin.Length != 7 || !fin.All(char.IsLetterOrDigit))
        {
            ShowError("FİN kod 7 simvoldan (rəqəm və ya hərf) ibarət olmalıdır.");
            return false;
        }

        var parameters = new (string, object?)[]
        {
            ("@name", fullName),
            ("@fin", fin),
            ("@birth", Util.FormatDate(birthDatePicker.Value)),
            ("@gender", genderBox.SelectedItem?.ToString() ?? ""),
            ("@phone", phoneBox.Text.Trim()),
            ("@address", addressBox.Text.Trim()),
            ("@blood", bloodTypeBox.SelectedItem?.ToString() ?? ""),
            ("@registration", Util.FormatDate(registrationPicker.Value)),
            ("@id", currentId)
        };

        try
        {
            if (currentId == null)
            {
                Database.Execute("""
                    INSERT INTO Patients (FullName, FinCode, BirthDate, Gender, Phone, Address, BloodType, RegistrationDate)
                    VALUES (@name, @fin, @birth, @gender, @phone, @address, @blood, @registration)
                    """, parameters);
            }
            else
            {
                Database.Execute("""
                    UPDATE Patients
                    SET FullName = @name, FinCode = @fin, BirthDate = @birth, Gender = @gender,
                        Phone = @phone, Address = @address, BloodType = @blood,
                        RegistrationDate = @registration
                    WHERE Id = @id
                    """, parameters);
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            ShowError("Bu FİN kodla xəstə artıq qeydiyyatdadır.");
            return false;
        }

        return true;
    }
}
