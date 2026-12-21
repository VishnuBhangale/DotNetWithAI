using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsumeSalaryPredictionModel.Models
{
    public class SalaryPrediction
    {
        [ColumnName("Score")]
        public float Score { get; set; }
    }
}
