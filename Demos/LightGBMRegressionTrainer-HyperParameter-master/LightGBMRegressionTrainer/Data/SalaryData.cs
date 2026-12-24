using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace LightGBMRegressionTrainer.Data
{
    public class SalaryData
    {
        [LoadColumn(0)]
        public float Experience { get; set; }

        [LoadColumn(1)]
        public float SkillScore { get; set; }

        [LoadColumn(2)]
        public float CertificationCount { get; set; }

        [LoadColumn(3)]
        public float CommunicationScore { get; set; }

        [LoadColumn(4)]
        public float ProjectsCompleted { get; set; }

        [LoadColumn(5)]
        [ColumnName("Label")]
        public float Salary { get; set; }
    }

}
