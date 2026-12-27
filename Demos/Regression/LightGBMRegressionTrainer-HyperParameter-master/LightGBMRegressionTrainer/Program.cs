using LightGBMRegressionTrainer.Data;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.LightGbm;

var mlContext = new MLContext(seed: 42);

string dataPath = Path.Combine(AppContext.BaseDirectory,"DataSet", "EmployeeSalaryDataset.csv");

if (!File.Exists(dataPath))
{
    Console.WriteLine($"CSV file not found: {dataPath}");
    return;
}

// 1. Load historical salary data.
IDataView data = mlContext.Data.LoadFromTextFile<SalaryData>(path: dataPath,hasHeader: true, separatorChar: ',');

// 2. Keep a separate test set.
var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

var pipeline = mlContext.Transforms.Concatenate(
        "Features",
        nameof(SalaryData.Experience),
        nameof(SalaryData.SkillScore),
        nameof(SalaryData.CertificationCount),
        nameof(SalaryData.CommunicationScore),
        nameof(SalaryData.ProjectsCompleted));


var configurations = new[]
{
    new
    {
        Name = "A - Baseline",
        LearningRate = 0.05,
        Iterations = 100,
        Leaves = 15,
        MinLeaf = 10
    },
    new
    {
        Name = "B - More trees",
        LearningRate = 0.03,
        Iterations = 300,
        Leaves = 15,
        MinLeaf = 10
    },
    new
    {
        Name = "C - More complex",
        LearningRate = 0.05,
        Iterations = 300,
        Leaves = 31,
        MinLeaf = 10
    },
    new
    {
        Name = "D - Regularized",
        LearningRate = 0.05,
        Iterations = 300,
        Leaves = 15,
        MinLeaf = 20
    }
};


ITransformer? bestModel = null;
string bestConfiguration = "";
double bestRmse = double.PositiveInfinity;

foreach (var config in configurations)
{
    var options = new LightGbmRegressionTrainer.Options
    {
        LabelColumnName = "Label",
        FeatureColumnName = "Features",
        LearningRate = config.LearningRate,
        NumberOfIterations = config.Iterations,
        NumberOfLeaves = config.Leaves,
        MinimumExampleCountPerLeaf = config.MinLeaf,

    };

    var candidatePipeline = pipeline.Append(mlContext.Regression.Trainers.LightGbm(options));

    // Train this configuration.
    ITransformer candidateModel = candidatePipeline.Fit(split.TrainSet);

    // Evaluate on validation data, not training data.
    IDataView validationPredictions = candidateModel.Transform(split.TestSet);

    var metrics = mlContext.Regression.Evaluate(validationPredictions,
        labelColumnName: "Label",
        scoreColumnName: "Score");

    Console.WriteLine(
        $"{config.Name,-20} " +
        $"RMSE={metrics.RootMeanSquaredError:F4}, " +
        $"MAE={metrics.MeanAbsoluteError:F4}, " +
        $"R2={metrics.RSquared:F4}");

    // Lower validation RMSE is better.
    if (metrics.RootMeanSquaredError < bestRmse)
    {
        bestRmse = metrics.RootMeanSquaredError;
        bestModel = candidateModel;
        bestConfiguration = config.Name;
    }
}

Console.WriteLine();
Console.WriteLine($"Best configuration: {bestConfiguration}");
Console.WriteLine($"Best validation RMSE: {bestRmse:F4}");
