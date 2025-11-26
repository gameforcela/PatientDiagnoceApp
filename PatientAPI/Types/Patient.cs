namespace PatientAPI.Types;

public enum Gender
{
    Male = 0,
    Female = 1
}

public enum Ethnicity
{
    Caucasian = 0,
    AfricanAmerican = 1,
    Asian = 2,
    Other = 3
}

public enum EducationLevel
{
    None = 0,
    HighSchool = 1,
    Bachelors = 2,
    Higher = 3
}

public record Patient(
    // Patient ID
    int PatientID,

    // Personal Information
    string Name,

    // Demographic Details
    int Age,
    Gender Gender,
    Ethnicity Ethnicity,
    EducationLevel EducationLevel,

    // Lifestyle Factors
    double BMI,
    bool Smoking,
    double AlcoholConsumption,
    double PhysicalActivity,
    int DietQuality,
    int SleepQuality,

    // Medical History
    bool FamilyHistoryAlzheimers,
    bool CardiovascularDisease,
    bool Diabetes,
    bool Depression,
    bool HeadInjury,
    bool Hypertension,

    // Clinical Measurements
    int SystolicBP,
    int DiastolicBP,
    int CholesterolTotal,
    int CholesterolLDL,
    int CholesterolHDL,
    int CholesterolTriglycerides,

    // Cognitive and Functional Assessments
    int MMSE,
    int FunctionalAssessment,
    bool MemoryComplaints,
    bool BehavioralProblems,
    int ADL,

    // Symptoms
    bool Confusion,
    bool Disorientation,
    bool PersonalityChanges,
    bool DifficultyCompletingTasks,
    bool Forgetfulness
);
