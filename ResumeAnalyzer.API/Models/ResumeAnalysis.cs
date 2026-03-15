using System;

namespace ResumeAnalyzer.API.Models
{
    public class ResumeAnalysis
    {
        public int Id { get; set; }

        public int ResumeId { get; set; }

        public int AtsScore { get; set; }

        public string MissingSkills { get; set; }

        public string Suggestions { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
