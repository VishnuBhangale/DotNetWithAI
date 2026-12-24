using LightGBMConsumer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;

namespace LightGBMConsumer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryPredictionController : ControllerBase
    {
        private readonly PredictionEnginePool<SalaryPredictionRequest,SalaryModelOutput> _predictionEnginePool;

        public SalaryPredictionController(PredictionEnginePool<SalaryPredictionRequest,
                SalaryModelOutput> predictionEnginePool)
        {
            _predictionEnginePool = predictionEnginePool;
        }

        [HttpPost("predict")]
        public ActionResult Predict([FromBody] SalaryPredictionRequest request)
        {
            var prediction = _predictionEnginePool.Predict(
                modelName: "SalaryLightGbm",
                example: request);

            var response = new SalaryPredictionResponse
            {
                PredictedSalary = decimal.Round(
                    (decimal)prediction.PredicatedSalary,
                    0),
                Currency = "INR",
                ModelName = "LightGBM Regression"
            };

            return Ok(response);
        }

    }
}
