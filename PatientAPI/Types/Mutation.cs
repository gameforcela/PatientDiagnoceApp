using PatientAPI.Services;

namespace PatientAPI.Types;

[MutationType]
public static class Mutation
{
    /// <summary>
    /// Vytvoří nového pacienta
    /// Creates a new patient
    /// </summary>
    public static Patient CreatePatient(CreatePatientInput input, PatientService patientService)
    {
        return patientService.CreatePatient(
            name: input.Name,
            age: input.Age,
            gender: input.Gender,
            ethnicity: input.Ethnicity,
            educationLevel: input.EducationLevel,
            bmi: input.BMI,
            smoking: input.Smoking,
            alcoholConsumption: input.AlcoholConsumption,
            physicalActivity: input.PhysicalActivity,
            dietQuality: input.DietQuality,
            sleepQuality: input.SleepQuality,
            familyHistoryAlzheimers: input.FamilyHistoryAlzheimers,
            cardiovascularDisease: input.CardiovascularDisease,
            diabetes: input.Diabetes,
            depression: input.Depression,
            headInjury: input.HeadInjury,
            hypertension: input.Hypertension,
            systolicBP: input.SystolicBP,
            diastolicBP: input.DiastolicBP,
            cholesterolTotal: input.CholesterolTotal,
            cholesterolLDL: input.CholesterolLDL,
            cholesterolHDL: input.CholesterolHDL,
            cholesterolTriglycerides: input.CholesterolTriglycerides,
            mmse: input.MMSE,
            functionalAssessment: input.FunctionalAssessment,
            memoryComplaints: input.MemoryComplaints,
            behavioralProblems: input.BehavioralProblems,
            adl: input.ADL,
            confusion: input.Confusion,
            disorientation: input.Disorientation,
            personalityChanges: input.PersonalityChanges,
            difficultyCompletingTasks: input.DifficultyCompletingTasks,
            forgetfulness: input.Forgetfulness
        );
    }

    /// <summary>
    /// Aktualizuje diagnostické údaje u konkrétního pacienta
    /// Updates diagnostic data for a specific patient
    /// </summary>
    public static Diagnose? UpdateDiagnosis(UpdateDiagnosisInput input, PatientService patientService)
    {
        return patientService.UpdateDiagnosis(
            patientId: input.PatientID,
            diagnosis: input.Diagnosis,
            systolicBP: input.SystolicBP,
            diastolicBP: input.DiastolicBP,
            cholesterolTotal: input.CholesterolTotal,
            cholesterolLDL: input.CholesterolLDL,
            cholesterolHDL: input.CholesterolHDL,
            cholesterolTriglycerides: input.CholesterolTriglycerides,
            mmse: input.MMSE,
            functionalAssessment: input.FunctionalAssessment,
            adl: input.ADL
        );
    }
}
