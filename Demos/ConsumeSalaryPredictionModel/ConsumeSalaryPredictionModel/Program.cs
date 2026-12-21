using ConsumeSalaryPredictionModel.Models;
using Microsoft.Extensions.ML;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Locate Trained ML.NET Model
string modelPath = Path.Combine(AppContext.BaseDirectory, "MLModel", "SalaryPredictionModel.zip");

// Register Prediction Engine Pool
builder.Services.AddPredictionEnginePool<SalaryData, SalaryPrediction>()
.FromFile(modelName: "SalaryPredictor", filePath: modelPath,
watchForChanges: false
);


var app = builder.Build();
app.MapDefaultControllerRoute();  //{controller=Home}/{action=Index}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();


app.Run();
