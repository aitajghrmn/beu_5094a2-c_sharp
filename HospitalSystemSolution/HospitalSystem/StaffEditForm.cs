namespace HospitalSystem;

public class StaffEditForm : EditForm
{
    private readonly int? currentId;
    private readonly TextBox fullNameBox;
    private readonly ComboBox positionBox;
    private readonly ComboBox departmentBox;
    private readonly TextBox specialtyBox;
    private readonly TextBox phoneBox;
    private readonly TextBox emailBox;
    private readonly DateTimePicker hireDatePicker;
    private readonly NumericUpDown salaryBox;

    public StaffEditForm(int? staffId = null, string? defaultPosition = null)
        : base(staffId == null ? "Yeni işçi" : "İşçi məlumatlarını redaktə et")
    {
        currentId = staffId;

        fullNameBox = AddRow("Ad, soyad, ata adı:", new TextBox());
        positionBox = AddRow("Vəzifə:", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        positionBox.Items.AddRange(new object[]
        {
            "Həkim", "Tibb bacısı", "Laborant", "İnzibati işçi", "Texniki işçi"
        });
        positionBox.SelectedIndex = 0;

        departmentBox = AddRow("Şöbə:", new ComboBox());
        FillCombo(departmentBox, Database.Query("SELECT Id, Name FROM Departments ORDER BY Name"), "Name");

        specialtyBox = AddRow("İxtisas:", new TextBox());
        phoneBox = AddRow("Telefon:", new TextBox());
        emailBox = AddRow("E-poçt:", new TextBox());
        hireDatePicker = AddRow("İşə qəbul tarixi:", new DateTimePicker { Format = DateTimePickerFormat.Short });
        salaryBox = AddRow("Maaş (AZN):", new NumericUpDown
        {
            DecimalPlaces = 2,
            Maximum = 100000,
            Increment = 50
        });

        if (defaultPosition != null)
        {
            positionBox.SelectedItem = defaultPosition;
        }

        if (staffId != null)
        {
            LoadStaff(staffId.Value);
        }
    }

    private void LoadStaff(int id)
    {
        var table = Database.Query("SELECT * FROM Staff WHERE Id = @id", ("@id", id));
        if (table.Rows.Count == 0)
        {
            return;
        }

        var row = table.Rows[0];
        fullNameBox.Text = Util.Str(row, "FullName");
        positionBox.SelectedItem = Util.Str(row, "Position");
        if (row["DepartmentId"] != DBNull.Value)
        {
            departmentBox.SelectedValue = Convert.ToInt64(row["DepartmentId"]);
        }
        specialtyBox.Text = Util.Str(row, "Specialty");
        phoneBox.Text = Util.Str(row, "Phone");
        emailBox.Text = Util.Str(row, "Email");
        hireDatePicker.Value = Util.ParseDate(Util.Str(row, "HireDate"));
        salaryBox.Value = Convert.ToDecimal(row["Salary"]);
    }

    protected override bool TrySave()
    {
        var fullName = fullNameBox.Text.Trim();
        var position = positionBox.SelectedItem?.ToString() ?? "";
        var specialty = specialtyBox.Text.Trim();
        var email = emailBox.Text.Trim();

        if (fullName.Length == 0)
        {
            ShowError("Ad, soyad daxil edilməlidir.");
            return false;
        }

        if (position == "Həkim" && specialty.Length == 0)
        {
            ShowError("Həkim üçün ixtisas daxil edilməlidir.");
            return false;
        }

        if (email.Length > 0 && !email.Contains('@'))
        {
            ShowError("E-poçt ünvanı düzgün deyil.");
            return false;
        }

        var parameters = new (string, object?)[]
        {
            ("@name", fullName),
            ("@position", position),
            ("@department", departmentBox.SelectedValue),
            ("@specialty", specialty),
            ("@phone", phoneBox.Text.Trim()),
            ("@email", email),
            ("@hire", Util.FormatDate(hireDatePicker.Value)),
            ("@salary", (double)salaryBox.Value),
            ("@id", currentId)
        };

        if (currentId == null)
        {
            Database.Execute("""
                INSERT INTO Staff (FullName, Position, DepartmentId, Specialty, Phone, Email, HireDate, Salary)
                VALUES (@name, @position, @department, @specialty, @phone, @email, @hire, @salary)
                """, parameters);
        }
        else
        {
            Database.Execute("""
                UPDATE Staff
                SET FullName = @name, Position = @position, DepartmentId = @department,
                    Specialty = @specialty, Phone = @phone, Email = @email,
                    HireDate = @hire, Salary = @salary
                WHERE Id = @id
                """, parameters);
        }

        return true;
    }
}
