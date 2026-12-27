using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerChurnPrediction.Model
{
    public class ChurnData
    {
        [LoadColumn(0)]
        public float MonthlyBill { get; set; }
        [LoadColumn(1)]
        public float Complaints { get; set; }
        [LoadColumn(2)]
        public float MonthsWithCompany { get; set; }
        [LoadColumn(3)]
        public bool Label { get; set; }
    }
}
