using Microsoft.ML;
using SDCARegressionSalaryPrediction.Models;

var mlContext = new MLContext();

//loading data
var csvPath = System.IO.Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "DataSetFile", "EmployeeSalaryDataset.csv");
var data =mlContext.Data.LoadFromTextFile<EmployeeInput>(csvPath, separatorChar: ',',hasHeader: true);
var splitData = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);
var trainingData = splitData.TrainSet;
var testingData = splitData.TestSet;
var pipeline = mlContext.Transforms.Concatenate("Features", nameof(EmployeeInput.Experience), nameof(EmployeeInput.SkillScore),
    nameof(EmployeeInput.CertificationCount), nameof(EmployeeInput.ProjectsCompleted), nameof(EmployeeInput.CommunicationScore)).Append(mlContext.Regression.Trainers.Sdca(labelColumnName: "Salary",
featureColumnName: "Features")
);

var model = pipeline.Fit(trainingData); //train

var predictions = model.Transform(testingData);
var metrics = mlContext.Regression.Evaluate(
    predictions,
    labelColumnName: "Salary");

Console.WriteLine("Model Evaluation");
Console.WriteLine("-------------------------");
Console.WriteLine($"MAE: {metrics.MeanAbsoluteError}");
Console.WriteLine($"MSE: {metrics.MeanSquaredError}");
Console.WriteLine($"RMSE: {metrics.RootMeanSquaredError}");
Console.WriteLine($"R2 Score: {metrics.RSquared}");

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

// Save model to the web app's expected location
string modelDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ConsumeSalaryPredictionModel", "ConsumeSalaryPredictionModel", "bin", "Debug", "net10.0", "MLModel");
Directory.CreateDirectory(modelDir);
string modelPath = Path.Combine(modelDir, "SalaryPredictionModel.zip");
mlContext.Model.Save(model, trainingData.Schema, modelPath);
Console.WriteLine("\nModel saved successfully.");
Console.WriteLine(modelPath);




