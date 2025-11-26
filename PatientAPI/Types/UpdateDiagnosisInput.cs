namespace PatientAPI.Types;

public record UpdateDiagnosisInput(
    int PatientID,
    bool Diagnosis,
    int SystolicBP,
    int DiastolicBP,
    int CholesterolTotal,
    int CholesterolLDL,
    int CholesterolHDL,
    int CholesterolTriglycerides,
    int MMSE,
    int FunctionalAssessment,
    int ADL
);
