using Microsoft.ML;
using SDCARegressionSalaryPrediction.Models;

var mlContext = new MLContext();

//loading data
var csvPath = System.IO.Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "DataSetFile", "EmployeeSalaryDataset.csv");
var data =mlContext.Data.LoadFromTextFile<EmployeeInput>(csvPath, separatorChar: ',',hasHeader: true);

var pipeline = mlContext.Transforms.Concatenate("Features", nameof(EmployeeInput.Experience), nameof(EmployeeInput.SkillScore),
    nameof(EmployeeInput.CertificationCount), nameof(EmployeeInput.ProjectsCompleted), nameof(EmployeeInput.CommunicationScore)).Append(mlContext.Regression.Trainers.Sdca(labelColumnName: "Salary",
featureColumnName: "Features")
);

var model =pipeline.Fit(data); //train

var predictionEngine =mlContext.Model.CreatePredictionEngine
<EmployeeInput,SalaryPrediction>(model);

var employee =new EmployeeInput()
{
    Experience = 5,
    SkillScore = 4,
    CertificationCount =1,
    ProjectsCompleted=2,
    CommunicationScore=5
};

var result = predictionEngine.Predict(employee);
Console.WriteLine($"Predicted Salary : {result.Score}");




