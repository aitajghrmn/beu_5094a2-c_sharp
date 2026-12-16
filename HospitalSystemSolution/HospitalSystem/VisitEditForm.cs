namespace HospitalSystem;

public class VisitEditForm : EditForm
{
    private readonly int? currentId;
    private readonly ComboBox patientBox;
    private readonly ComboBox doctorBox;
    private readonly DateTimePicker visitPicker;
    private readonly TextBox complaintBox;
    private readonly TextBox diagnosisBox;
    private readonly TextBox treatmentBox;

    public VisitEditForm(int? visitId = null)
        : base(visitId == null ? "Yeni qəbul" : "Qəbulu redaktə et")
    {
        currentId = visitId;

        patientBox = AddRow("Xəstə:", new ComboBox());
        FillCombo(patientBox, Database.Query(
            "SELECT Id, FullName || ' (' || FinCode || ')' AS Name FROM Patients ORDER BY FullName"), "Name");

        doctorBox = AddRow("Həkim:", new ComboBox());
        FillCombo(doctorBox, Database.Query(
            "SELECT Id, FullName || ' - ' || IFNULL(Specialty, '') AS Name FROM Staff WHERE Position = 'Həkim' ORDER BY FullName"), "Name");

        visitPicker = AddRow("Qəbul tarixi:", new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "yyyy-MM-dd HH:mm",
            Value = DateTime.Now
        });
        complaintBox = AddRow("Şikayət:", MultilineBox());
        diagnosisBox = AddRow("Diaqnoz:", MultilineBox());
        treatmentBox = AddRow("Müalicə:", MultilineBox());

        if (visitId != null)
        {
            LoadVisit(visitId.Value);
        }
    }

    private void LoadVisit(int id)
    {
        var table = Database.Query("SELECT * FROM Visits WHERE Id = @id", ("@id", id));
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
        visitPicker.Value = Util.ParseDateTime(Util.Str(row, "VisitDate"));
        complaintBox.Text = Util.Str(row, "Complaint");
        diagnosisBox.Text = Util.Str(row, "Diagnosis");
        treatmentBox.Text = Util.Str(row, "Treatment");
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

        var parameters = new (string, object?)[]
        {
            ("@patient", patientBox.SelectedValue),
            ("@doctor", doctorBox.SelectedValue),
            ("@date", Util.FormatDateTime(visitPicker.Value)),
            ("@complaint", complaintBox.Text.Trim()),
            ("@diagnosis", diagnosisBox.Text.Trim()),
            ("@treatment", treatmentBox.Text.Trim()),
            ("@id", currentId)
        };

        if (currentId == null)
        {
            Database.Execute("""
                INSERT INTO Visits (PatientId, DoctorId, VisitDate, Complaint, Diagnosis, Treatment)
                VALUES (@patient, @doctor, @date, @complaint, @diagnosis, @treatment)
                """, parameters);
        }
        else
        {
            Database.Execute("""
                UPDATE Visits
                SET PatientId = @patient, DoctorId = @doctor, VisitDate = @date,
                    Complaint = @complaint, Diagnosis = @diagnosis, Treatment = @treatment
                WHERE Id = @id
                """, parameters);
        }

        return true;
    }
}
