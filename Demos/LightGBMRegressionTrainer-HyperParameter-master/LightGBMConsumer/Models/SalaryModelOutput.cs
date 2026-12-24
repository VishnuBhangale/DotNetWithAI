using Microsoft.ML.Data;

namespace LightGBMConsumer.Models
{
    public class SalaryModelOutput
    {
        [ColumnName("Score")]
        public float PredicatedSalary { get; set; }

    }
}
