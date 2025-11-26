# Patient GraphQL API

## Overview
This is a GraphQL API for managing Alzheimer's disease patient data, including demographic information, medical history, clinical measurements, and diagnostic results over time.

## Running the Application

```bash
dotnet run
```

The GraphQL endpoint will be available at: `http://localhost:5095/graphql`

You can access Banana Cake Pop (GraphQL IDE) at: `http://localhost:5095/graphql/`

## API Features

### 1. Query: Get List of Patients (Seznam pacientů se základními údaji)

Returns a list of all patients with basic information including name, age, and last diagnosis.

**GraphQL Query:**
```graphql
query GetPatients {
  patients {
    patientID
    name
    age
    lastDiagnosis
    lastDiagnosisDate
  }
}
```

**Example Response:**
```json
{
  "data": {
    "patients": [
      {
        "patientID": 4751,
        "name": "John Smith",
        "age": 75,
        "lastDiagnosis": true,
        "lastDiagnosisDate": "2025-11-26T10:30:00Z"
      }
    ]
  }
}
```

### 2. Query: Get Patient Details (Detailní data pacienta včetně diagnostické historie)

Returns detailed information about a specific patient including all their diagnostic results over time.

**GraphQL Query:**
```graphql
query GetPatientById($patientId: Int!) {
  patientById(patientId: $patientId) {
    patient {
      patientID
      name
      age
      gender
      ethnicity
      educationLevel
      bmi
      smoking
      alcoholConsumption
      physicalActivity
      dietQuality
      sleepQuality
      familyHistoryAlzheimers
      cardiovascularDisease
      diabetes
      depression
      headInjury
      hypertension
      systolicBP
      diastolicBP
      cholesterolTotal
      cholesterolLDL
      cholesterolHDL
      cholesterolTriglycerides
      mmse
      functionalAssessment
      memoryComplaints
      behavioralProblems
      adl
      confusion
      disorientation
      personalityChanges
      difficultyCompletingTasks
      forgetfulness
    }
    diagnosticHistory {
      diagnosisID
      diagnosisDate
      diagnosis
      systolicBP
      diastolicBP
      cholesterolTotal
      cholesterolLDL
      cholesterolHDL
      cholesterolTriglycerides
      mmse
      functionalAssessment
      adl
    }
  }
}
```

**Variables:**
```json
{
  "patientId": 4751
}
```

### 3. Mutation: Create New Patient (Vytvoření nového pacienta)

Creates a new patient with all required information.

**GraphQL Mutation:**
```graphql
mutation CreatePatient($input: CreatePatientInput!) {
  createPatient(input: $input) {
    patientID
    name
    age
    gender
  }
}
```

**Variables:**
```json
{
  "input": {
    "name": "Jane Doe",
    "age": 72,
    "gender": "FEMALE",
    "ethnicity": "CAUCASIAN",
    "educationLevel": "BACHELORS",
    "bmi": 24.5,
    "smoking": false,
    "alcoholConsumption": 3.0,
    "physicalActivity": 4.0,
    "dietQuality": 8,
    "sleepQuality": 7,
    "familyHistoryAlzheimers": false,
    "cardiovascularDisease": false,
    "diabetes": false,
    "depression": false,
    "headInjury": false,
    "hypertension": false,
    "systolicBP": 120,
    "diastolicBP": 80,
    "cholesterolTotal": 200,
    "cholesterolLDL": 120,
    "cholesterolHDL": 60,
    "cholesterolTriglycerides": 150,
    "mmse": 28,
    "functionalAssessment": 9,
    "memoryComplaints": false,
    "behavioralProblems": false,
    "adl": 10,
    "confusion": false,
    "disorientation": false,
    "personalityChanges": false,
    "difficultyCompletingTasks": false,
    "forgetfulness": false
  }
}
```

### 4. Mutation: Update Diagnosis (Aktualizace diagnostických údajů)

Updates diagnostic data for a specific patient, creating a new entry in their diagnostic history.

**GraphQL Mutation:**
```graphql
mutation UpdateDiagnosis($input: UpdateDiagnosisInput!) {
  updateDiagnosis(input: $input) {
    diagnosisID
    patientID
    diagnosis
    diagnosisDate
    systolicBP
    diastolicBP
    cholesterolTotal
    mmse
    functionalAssessment
    adl
  }
}
```

**Variables:**
```json
{
  "input": {
    "patientID": 4751,
    "diagnosis": true,
    "systolicBP": 145,
    "diastolicBP": 88,
    "cholesterolTotal": 225,
    "cholesterolLDL": 135,
    "cholesterolHDL": 52,
    "cholesterolTriglycerides": 180,
    "mmse": 20,
    "functionalAssessment": 5,
    "adl": 6
  }
}
```

## Data Model

### Patient Type
Contains comprehensive patient information including:
- **Demographics**: PatientID, Name, Age, Gender, Ethnicity, EducationLevel
- **Lifestyle**: BMI, Smoking, AlcoholConsumption, PhysicalActivity, DietQuality, SleepQuality
- **Medical History**: FamilyHistoryAlzheimers, CardiovascularDisease, Diabetes, Depression, HeadInjury, Hypertension
- **Clinical Measurements**: Blood pressure, cholesterol levels
- **Cognitive Assessments**: MMSE, FunctionalAssessment, ADL, MemoryComplaints, BehavioralProblems
- **Symptoms**: Confusion, Disorientation, PersonalityChanges, DifficultyCompletingTasks, Forgetfulness

### Diagnose Type
Tracks diagnostic results over time:
- DiagnosisID
- PatientID
- Diagnosis (boolean indicating Alzheimer's)
- DiagnosisDate (timestamp)
- Clinical measurements at time of diagnosis

### Enums

**Gender:**
- MALE (0)
- FEMALE (1)

**Ethnicity:**
- CAUCASIAN (0)
- AFRICAN_AMERICAN (1)
- ASIAN (2)
- OTHER (3)

**EducationLevel:**
- NONE (0)
- HIGH_SCHOOL (1)
- BACHELORS (2)
- HIGHER (3)

## Sample Data

The API comes pre-loaded with 3 sample patients:
1. **John Smith** (ID: 4751) - 75 years old, male, with Alzheimer's diagnosis
2. **Mary Johnson** (ID: 4752) - 68 years old, female, with Alzheimer's diagnosis
3. **Robert Chen** (ID: 4753) - 82 years old, male, no Alzheimer's diagnosis

Each patient has diagnostic history showing progression over time.
