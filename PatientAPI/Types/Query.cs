using PatientAPI.Services;

namespace PatientAPI.Types;

[QueryType]
public static class Query
{
    /// <summary>
    /// Načte seznam všech pacientů se základními údaji (jméno, věk, poslední diagnóza)
    /// Gets a list of all patients with basic information (name, age, last diagnosis)
    /// </summary>
    public static IEnumerable<PatientBasicInfo> GetPatients(PatientService patientService)
    {
        var patients = patientService.GetPatients();

        return patients.Select(patient =>
        {
            var lastDiagnosis = patientService.GetLatestDiagnosis(patient.PatientID);
            return new PatientBasicInfo(
                PatientID: patient.PatientID,
                Name: patient.Name,
                Age: patient.Age,
                LastDiagnosis: lastDiagnosis?.Diagnosis,
                LastDiagnosisDate: lastDiagnosis?.DiagnosisDate
            );
        });
    }

    /// <summary>
    /// Načte detailní data jednoho pacienta včetně diagnostických výsledků v čase
    /// Gets detailed data for one patient including diagnostic results over time
    /// </summary>
    public static PatientDetail? GetPatientById(int patientId, PatientService patientService)
    {
        var patient = patientService.GetPatientById(patientId);
        if (patient == null)
        {
            return null;
        }

        var diagnoses = patientService.GetDiagnosesByPatientId(patientId).ToList();

        return new PatientDetail(
            Patient: patient,
            DiagnosticHistory: diagnoses
        );
    }
}
