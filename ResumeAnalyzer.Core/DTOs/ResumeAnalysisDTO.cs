using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeAnalyzer.Core.DTOs
{
    public class ResumeAnalysisDTO
    {
        public int ATSScore { get; set; }

        public string Skills { get; set; }

        public string MissingSkills { get; set; }

        public string Suggestions { get; set; }
    }
}
