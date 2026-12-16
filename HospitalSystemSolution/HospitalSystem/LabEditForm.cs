namespace HospitalSystem;

public class LabEditForm : EditForm
{
    private readonly int? currentId;
    private readonly ComboBox patientBox;
    private readonly ComboBox doctorBox;
    private readonly ComboBox testNameBox;
    private readonly TextBox resultBox;
    private readonly TextBox unitBox;
    private readonly TextBox rangeBox;
    private readonly DateTimePicker testDatePicker;
    private readonly TextBox notesBox;

    public LabEditForm(int? labId = null)
        : base(labId == null ? "Yeni analiz nəticəsi" : "Analiz nəticəsini redaktə et")
    {
        currentId = labId;

        patientBox = AddRow("Xəstə:", new ComboBox());
        FillCombo(patientBox, Database.Query(
            "SELECT Id, FullName || ' (' || FinCode || ')' AS Name FROM Patients ORDER BY FullName"), "Name");

        doctorBox = AddRow("Göndərən həkim:", new ComboBox());
        FillCombo(doctorBox, Database.Query(
            "SELECT Id, FullName || ' - ' || IFNULL(Specialty, '') AS Name FROM Staff WHERE Position = 'Həkim' ORDER BY FullName"), "Name");

        testNameBox = AddRow("Analizin adı:", new ComboBox { DropDownStyle = ComboBoxStyle.DropDown });
        testNameBox.Items.AddRange(new object[]
        {
            "Qan analizi (ümumi)",
            "Qan analizi (leykositlər)",
            "Hemoqlobin",
            "Qlükoza",
            "Xolesterin (ümumi)",
            "Kreatinin",
            "ALT",
            "AST",
            "Sidik analizi (ümumi)",
            "COVID-19 PCR"
        });

        resultBox = AddRow("Nəticə:", new TextBox());
        unitBox = AddRow("Ölçü vahidi:", new TextBox());
        rangeBox = AddRow("Norma aralığı:", new TextBox());
        testDatePicker = AddRow("Analiz tarixi:", new DateTimePicker { Format = DateTimePickerFormat.Short });
        notesBox = AddRow("Qeyd:", MultilineBox());

        if (labId != null)
        {
            LoadLab(labId.Value);
        }
    }

    private void LoadLab(int id)
    {
        var table = Database.Query("SELECT * FROM LabResults WHERE Id = @id", ("@id", id));
        if (table.Rows.Count == 0)
        {
            return;
        }

        var row = table.Rows[0];
        patientBox.SelectedValue = Convert.ToInt64(row["PatientId"]);
        if (row["DoctorId"] == DBNull.Value)
        {
            doctorBox.SelectedIndex = -1;
        }
        else
        {
            doctorBox.SelectedValue = Convert.ToInt64(row["DoctorId"]);
        }
        testNameBox.Text = Util.Str(row, "TestName");
        resultBox.Text = Util.Str(row, "Result");
        unitBox.Text = Util.Str(row, "Unit");
        rangeBox.Text = Util.Str(row, "ReferenceRange");
        testDatePicker.Value = Util.ParseDate(Util.Str(row, "TestDate"));
        notesBox.Text = Util.Str(row, "Notes");
    }

    protected override bool TrySave()
    {
        if (patientBox.SelectedValue == null)
        {
            ShowError("Xəstə seçilməlidir. Əvvəlcə xəstəni qeydiyyatdan keçirin.");
            return false;
        }

        if (doctorBox.SelectedValue == null)
        {
            ShowError("Həkim seçilməlidir.");
            return false;
        }

        var testName = testNameBox.Text.Trim();
        var result = resultBox.Text.Trim();

        if (testName.Length == 0)
        {
            ShowError("Analizin adı daxil edilməlidir.");
            return false;
        }

        if (result.Length == 0)
        {
            ShowError("Analizin nəticəsi daxil edilməlidir.");
            return false;
        }

        var parameters = new (string, object?)[]
        {
            ("@patient", patientBox.SelectedValue),
            ("@doctor", doctorBox.SelectedValue),
            ("@test", testName),
            ("@result", result),
            ("@unit", unitBox.Text.Trim()),
            ("@range", rangeBox.Text.Trim()),
            ("@date", Util.FormatDate(testDatePicker.Value)),
            ("@notes", notesBox.Text.Trim()),
            ("@id", currentId)
        };

        if (currentId == null)
        {
            Database.Execute("""
                INSERT INTO LabResults (PatientId, DoctorId, TestName, Result, Unit, ReferenceRange, TestDate, Notes)
                VALUES (@patient, @doctor, @test, @result, @unit, @range, @date, @notes)
                """, parameters);
        }
        else
        {
            Database.Execute("""
                UPDATE LabResults
                SET PatientId = @patient, DoctorId = @doctor, TestName = @test, Result = @result,
                    Unit = @unit, ReferenceRange = @range, TestDate = @date, Notes = @notes
                WHERE Id = @id
                """, parameters);
        }

        return true;
    }
}
