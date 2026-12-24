using System.ComponentModel.DataAnnotations;

namespace LightGBMConsumer.Models
{
    public class SalaryPredictionRequest
    {
        [Range(0, 60)]
        public float Experience { get; set; }

        [Range(0, 100)]
        public float SkillScore { get; set; }

        [Range(0, 50)]
        public float CertificationCount { get; set; }

        [Range(0, 100)]
        public float CommunicationScore { get; set; }

        [Range(0, 1000)]
        public float ProjectsCompleted { get; set; }
    }

}
