using CustomerChurnPrediction.Model;
using Microsoft.ML;
//BinaryClassification SdcaLogisticRegression
MLContext mlContext = new MLContext(seed: 1);
string dataPath = Path.Combine(AppContext.BaseDirectory, "DataSet", "CustomerChurnData.csv");
IDataView data = mlContext.Data.LoadFromTextFile<ChurnData>(dataPath,
hasHeader: true, separatorChar: ',');
var splitData = mlContext.Data.TrainTestSplit(data, testFraction: 0.2, seed: 1);
var trainingData = splitData.TrainSet;
var testingData = splitData.TestSet;
var pipeline = mlContext.Transforms.Concatenate("Features",
nameof(ChurnData.MonthlyBill),
nameof(ChurnData.Complaints),
nameof(ChurnData.MonthsWithCompany)
).Append(mlContext.Transforms.NormalizeMeanVariance("Features")
).Append(mlContext.BinaryClassification.Trainers
.SdcaLogisticRegression(labelColumnName: nameof(ChurnData.Label),
featureColumnName: "Features"
));
ITransformer model = pipeline.Fit(trainingData);
Console.WriteLine("Model training completed!");
var predictions = model.Transform(testingData);
var metrics = mlContext.BinaryClassification.Evaluate(predictions, labelColumnName:
nameof(ChurnData.Label)
);
Console.WriteLine("Model Evaluation");
Console.WriteLine($"Accuracy: {metrics.Accuracy:P2}");
Console.WriteLine($"AUC: {metrics.AreaUnderRocCurve:P2}");
Console.WriteLine($"F1 Score: {metrics.F1Score:P2}");
Console.WriteLine($"Precision: {metrics.PositivePrecision:P2}");
Console.WriteLine($"Recall: {metrics.PositiveRecall:P2}");
//Confusion Matrix
Console.WriteLine($"ROC-AUC:{ metrics.AreaUnderRocCurve:F4}");
Console.WriteLine($"PR-AUC:{ metrics.AreaUnderPrecisionRecallCurve:F4}");
Console.WriteLine("\n=== Confusion Matrix ===");
Console.WriteLine(
metrics.ConfusionMatrix.GetFormattedConfusionTable());

var predictionEngine = mlContext.Model.CreatePredictionEngine<ChurnData,
ChurnPrediction>(model);
//Provide new customer details:
var newCustomer = new ChurnData
{
    MonthlyBill = 250,
    Complaints = 1,
    MonthsWithCompany = 3
};
var result = predictionEngine.Predict(newCustomer);
Console.WriteLine("\nCustomer Churn Prediction");
Console.WriteLine($"Churn Probability: {result.Probability:P2}");
Console.WriteLine($"Prediction: {(result.PredictedLabel ? "Churn" : "Stay")}");