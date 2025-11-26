namespace PatientAPI.Types;

public record PatientBasicInfo(
    int PatientID,
    string Name,
    int Age,
    bool? LastDiagnosis,
    DateTime? LastDiagnosisDate
);
