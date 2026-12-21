namespace ConsumeSalaryPredictionModel.Dtos
{
    public class SalaryPredictionRequest
    {
        public float Experience { get; set; }
        public float SkillScore { get; set; }

        public float CertificationCount { get; set; }

        public float CommunicationScore { get; set; }

        public float ProjectsCompleted { get; set; }

        public float? Salary { get; set; }
        public string Currency { get; set; } = "INR";
    }
}
