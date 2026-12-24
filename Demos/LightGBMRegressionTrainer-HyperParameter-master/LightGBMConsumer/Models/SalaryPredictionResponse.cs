namespace LightGBMConsumer.Models
{
    public class SalaryPredictionResponse
    {
        public decimal PredictedSalary { get; set; }

        public string Currency { get; set; } = "INR";

        public string ModelName { get; set; } = "LightGBM Regression";
    }

}
