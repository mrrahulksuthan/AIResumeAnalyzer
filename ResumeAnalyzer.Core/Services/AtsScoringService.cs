using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeAnalyzer.Core.Services
{
    public class AtsScoringService
    {
        public int CalculateScore(List<string> resumeSkills, List<string> jobSkills)
        {
            if (jobSkills.Count == 0)
                return 0;

            int matched = resumeSkills
                .Intersect(jobSkills, StringComparer.OrdinalIgnoreCase)
                .Count();

            return (int)((double)matched / jobSkills.Count * 100);
        }
    }
}
