using LightGBMConsumer.Models;
using Microsoft.Extensions.ML;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Locate the trained model in the API output directory.
string modelPath = Path.Combine(AppContext.BaseDirectory,"MLModels","EmployeeSalaryLightGBMModel.zip");

if (!File.Exists(modelPath))
{
    throw new FileNotFoundException("Trained salary model was not found. " +
        "Train the model and copy it into the API Models folder.",
        modelPath);
}

// Register a reusable prediction engine pool.
builder.Services.AddPredictionEnginePool<SalaryPredictionRequest,SalaryModelOutput>().FromFile(modelName: "SalaryLightGbm",
        filePath: modelPath,
        watchForChanges: false);



var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers(); // attribute routing 
app.Run();
