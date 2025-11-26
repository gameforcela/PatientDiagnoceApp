namespace PatientAPI.Types;

public record Diagnose(
    // Diagnosis ID
    int DiagnosisID,

    // Patient Reference
    int PatientID,

    // Diagnosis Information
    bool Diagnosis,

    // Timestamp
    DateTime DiagnosisDate,

    // Clinical Measurements at time of diagnosis
    int SystolicBP,
    int DiastolicBP,
    int CholesterolTotal,
    int CholesterolLDL,
    int CholesterolHDL,
    int CholesterolTriglycerides,
    int MMSE,
    int FunctionalAssessment,
    int ADL
)
{
    // Navigation property (not included in primary constructor for GraphQL)
    public Patient? Patient { get; init; }
};
