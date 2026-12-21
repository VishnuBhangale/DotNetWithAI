using ConsumeSalaryPredictionModel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;
using System.Diagnostics;

namespace ConsumeSalaryPredictionModel.Controllers
{
    public class HomeController : Controller
    {
        private readonly PredictionEnginePool  <SalaryData, SalaryPrediction> _predictionEnginePool;
     public  HomeController(PredictionEnginePool<SalaryData, SalaryPrediction> predictionEnginePool) {
            _predictionEnginePool = predictionEnginePool;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var input = new SalaryData
            {
                Experience = 0,
                CertificationCount = 0,
                CommunicationScore = 0,
                ProjectsCompleted = 0,
                Salary = 0
            };
            // Generate
            return View(input);
        }

        [HttpPost]
        public IActionResult Index(SalaryData input)
        {
            // Generate prediction
            var prediction = _predictionEnginePool.Predict("SalaryPredictor", input);
            input.Salary = prediction.Score;
            
            return View(input);
        }
        
    }
}
