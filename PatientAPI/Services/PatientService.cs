using PatientAPI.Types;

namespace PatientAPI.Services;

public class PatientService
{
    private readonly List<Patient> _patients = new();
    private readonly List<Diagnose> _diagnoses = new();
    private int _nextPatientId = 0;
    private int _nextDiagnosisId = 1;

    public PatientService()
    {
        // Initialize with sample data
        SeedData();
    }

    private void SeedData()
    {
        // Add sample patients
        var patient1 = new Patient(
            PatientID: _nextPatientId++,
            Name: "John Smith",
            Age: 75,
            Gender: Gender.Male,
            Ethnicity: Ethnicity.Caucasian,
            EducationLevel: EducationLevel.Bachelors,
            BMI: 26.5,
            Smoking: false,
            AlcoholConsumption: 5.0,
            PhysicalActivity: 3.5,
            DietQuality: 7,
            SleepQuality: 6,
            FamilyHistoryAlzheimers: true,
            CardiovascularDisease: false,
            Diabetes: false,
            Depression: false,
            HeadInjury: false,
            Hypertension: true,
            SystolicBP: 140,
            DiastolicBP: 85,
            CholesterolTotal: 220,
            CholesterolLDL: 130,
            CholesterolHDL: 55,
            CholesterolTriglycerides: 175,
            MMSE: 22,
            FunctionalAssessment: 6,
            MemoryComplaints: true,
            BehavioralProblems: false,
            ADL: 7,
            Confusion: true,
            Disorientation: false,
            PersonalityChanges: true,
            DifficultyCompletingTasks: true,
            Forgetfulness: true
        );

        var patient2 = new Patient(
            PatientID: _nextPatientId++,
            Name: "Mary Johnson",
            Age: 68,
            Gender: Gender.Female,
            Ethnicity: Ethnicity.AfricanAmerican,
            EducationLevel: EducationLevel.HighSchool,
            BMI: 28.3,
            Smoking: false,
            AlcoholConsumption: 2.0,
            PhysicalActivity: 5.0,
            DietQuality: 8,
            SleepQuality: 7,
            FamilyHistoryAlzheimers: false,
            CardiovascularDisease: true,
            Diabetes: true,
            Depression: false,
            HeadInjury: false,
            Hypertension: true,
            SystolicBP: 150,
            DiastolicBP: 90,
            CholesterolTotal: 240,
            CholesterolLDL: 150,
            CholesterolHDL: 45,
            CholesterolTriglycerides: 225,
            MMSE: 18,
            FunctionalAssessment: 5,
            MemoryComplaints: true,
            BehavioralProblems: true,
            ADL: 5,
            Confusion: true,
            Disorientation: true,
            PersonalityChanges: true,
            DifficultyCompletingTasks: true,
            Forgetfulness: true
        );

        var patient3 = new Patient(
            PatientID: _nextPatientId++,
            Name: "Robert Chen",
            Age: 82,
            Gender: Gender.Male,
            Ethnicity: Ethnicity.Asian,
            EducationLevel: EducationLevel.Higher,
            BMI: 23.1,
            Smoking: false,
            AlcoholConsumption: 0.0,
            PhysicalActivity: 2.0,
            DietQuality: 9,
            SleepQuality: 5,
            FamilyHistoryAlzheimers: true,
            CardiovascularDisease: false,
            Diabetes: false,
            Depression: true,
            HeadInjury: false,
            Hypertension: false,
            SystolicBP: 125,
            DiastolicBP: 75,
            CholesterolTotal: 190,
            CholesterolLDL: 110,
            CholesterolHDL: 60,
            CholesterolTriglycerides: 100,
            MMSE: 26,
            FunctionalAssessment: 8,
            MemoryComplaints: false,
            BehavioralProblems: false,
            ADL: 9,
            Confusion: false,
            Disorientation: false,
            PersonalityChanges: false,
            DifficultyCompletingTasks: false,
            Forgetfulness: false
        );

        _patients.Add(patient1);
        _patients.Add(patient2);
        _patients.Add(patient3);

        // Add sample diagnoses with history
        _diagnoses.Add(new Diagnose(
            DiagnosisID: _nextDiagnosisId++,
            PatientID: patient1.PatientID,
            Diagnosis: false,
            DiagnosisDate: DateTime.UtcNow.AddMonths(-12),
            SystolicBP: 135,
            DiastolicBP: 82,
            CholesterolTotal: 210,
            CholesterolLDL: 125,
            CholesterolHDL: 58,
            CholesterolTriglycerides: 165,
            MMSE: 26,
            FunctionalAssessment: 8,
            ADL: 9
        ) { Patient = patient1 });

        _diagnoses.Add(new Diagnose(
            DiagnosisID: _nextDiagnosisId++,
            PatientID: patient1.PatientID,
            Diagnosis: false,
            DiagnosisDate: DateTime.UtcNow.AddMonths(-6),
            SystolicBP: 138,
            DiastolicBP: 84,
            CholesterolTotal: 215,
            CholesterolLDL: 128,
            CholesterolHDL: 56,
            CholesterolTriglycerides: 170,
            MMSE: 24,
            FunctionalAssessment: 7,
            ADL: 8
        ) { Patient = patient1 });

        _diagnoses.Add(new Diagnose(
            DiagnosisID: _nextDiagnosisId++,
            PatientID: patient1.PatientID,
            Diagnosis: true,
            DiagnosisDate: DateTime.UtcNow,
            SystolicBP: 140,
            DiastolicBP: 85,
            CholesterolTotal: 220,
            CholesterolLDL: 130,
            CholesterolHDL: 55,
            CholesterolTriglycerides: 175,
            MMSE: 22,
            FunctionalAssessment: 6,
            ADL: 7
        ) { Patient = patient1 });

        _diagnoses.Add(new Diagnose(
            DiagnosisID: _nextDiagnosisId++,
            PatientID: patient2.PatientID,
            Diagnosis: true,
            DiagnosisDate: DateTime.UtcNow.AddMonths(-3),
            SystolicBP: 150,
            DiastolicBP: 90,
            CholesterolTotal: 240,
            CholesterolLDL: 150,
            CholesterolHDL: 45,
            CholesterolTriglycerides: 225,
            MMSE: 18,
            FunctionalAssessment: 5,
            ADL: 5
        ) { Patient = patient2 });

        _diagnoses.Add(new Diagnose(
            DiagnosisID: _nextDiagnosisId++,
            PatientID: patient3.PatientID,
            Diagnosis: false,
            DiagnosisDate: DateTime.UtcNow.AddMonths(-1),
            SystolicBP: 125,
            DiastolicBP: 75,
            CholesterolTotal: 190,
            CholesterolLDL: 110,
            CholesterolHDL: 60,
            CholesterolTriglycerides: 100,
            MMSE: 26,
            FunctionalAssessment: 8,
            ADL: 9
        ) { Patient = patient3 });
    }

    // Query methods
    public IEnumerable<Patient> GetPatients()
    {
        return _patients;
    }

    public Patient? GetPatientById(int patientId)
    {
        return _patients.FirstOrDefault(p => p.PatientID == patientId);
    }

    public IEnumerable<Diagnose> GetDiagnosesByPatientId(int patientId)
    {
        return _diagnoses
            .Where(d => d.PatientID == patientId)
            .OrderBy(d => d.DiagnosisDate);
    }

    public Diagnose? GetLatestDiagnosis(int patientId)
    {
        return _diagnoses
            .Where(d => d.PatientID == patientId)
            .OrderByDescending(d => d.DiagnosisDate)
            .FirstOrDefault();
    }

    // Mutation methods
    public Patient CreatePatient(
        string name,
        int age,
        Gender gender,
        Ethnicity ethnicity,
        EducationLevel educationLevel,
        double bmi,
        bool smoking,
        double alcoholConsumption,
        double physicalActivity,
        int dietQuality,
        int sleepQuality,
        bool familyHistoryAlzheimers,
        bool cardiovascularDisease,
        bool diabetes,
        bool depression,
        bool headInjury,
        bool hypertension,
        int systolicBP,
        int diastolicBP,
        int cholesterolTotal,
        int cholesterolLDL,
        int cholesterolHDL,
        int cholesterolTriglycerides,
        int mmse,
        int functionalAssessment,
        bool memoryComplaints,
        bool behavioralProblems,
        int adl,
        bool confusion,
        bool disorientation,
        bool personalityChanges,
        bool difficultyCompletingTasks,
        bool forgetfulness
    )
    {
        var patient = new Patient(
            PatientID: _nextPatientId++,
            Name: name,
            Age: age,
            Gender: gender,
            Ethnicity: ethnicity,
            EducationLevel: educationLevel,
            BMI: bmi,
            Smoking: smoking,
            AlcoholConsumption: alcoholConsumption,
            PhysicalActivity: physicalActivity,
            DietQuality: dietQuality,
            SleepQuality: sleepQuality,
            FamilyHistoryAlzheimers: familyHistoryAlzheimers,
            CardiovascularDisease: cardiovascularDisease,
            Diabetes: diabetes,
            Depression: depression,
            HeadInjury: headInjury,
            Hypertension: hypertension,
            SystolicBP: systolicBP,
            DiastolicBP: diastolicBP,
            CholesterolTotal: cholesterolTotal,
            CholesterolLDL: cholesterolLDL,
            CholesterolHDL: cholesterolHDL,
            CholesterolTriglycerides: cholesterolTriglycerides,
            MMSE: mmse,
            FunctionalAssessment: functionalAssessment,
            MemoryComplaints: memoryComplaints,
            BehavioralProblems: behavioralProblems,
            ADL: adl,
            Confusion: confusion,
            Disorientation: disorientation,
            PersonalityChanges: personalityChanges,
            DifficultyCompletingTasks: difficultyCompletingTasks,
            Forgetfulness: forgetfulness
        );

        _patients.Add(patient);
        return patient;
    }

    public Diagnose? UpdateDiagnosis(
        int patientId,
        bool diagnosis,
        int systolicBP,
        int diastolicBP,
        int cholesterolTotal,
        int cholesterolLDL,
        int cholesterolHDL,
        int cholesterolTriglycerides,
        int mmse,
        int functionalAssessment,
        int adl
    )
    {
        var patient = GetPatientById(patientId);
        if (patient == null)
        {
            return null;
        }

        var newDiagnosis = new Diagnose(
            DiagnosisID: _nextDiagnosisId++,
            PatientID: patientId,
            Diagnosis: diagnosis,
            DiagnosisDate: DateTime.UtcNow,
            SystolicBP: systolicBP,
            DiastolicBP: diastolicBP,
            CholesterolTotal: cholesterolTotal,
            CholesterolLDL: cholesterolLDL,
            CholesterolHDL: cholesterolHDL,
            CholesterolTriglycerides: cholesterolTriglycerides,
            MMSE: mmse,
            FunctionalAssessment: functionalAssessment,
            ADL: adl
        ) { Patient = patient };

        _diagnoses.Add(newDiagnosis);
        return newDiagnosis;
    }
}
