namespace PatientAPI.Types;

public record PatientDetail(
    Patient Patient,
    IEnumerable<Diagnose> DiagnosticHistory
);
