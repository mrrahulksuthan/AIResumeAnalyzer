using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeAnalyzer.Core.Services
{
    public class ResumeSuggestionService
    {
        public List<string> GenerateSuggestions(List<string> missingSkills)
        {
            var suggestions = new List<string>();

            foreach (var skill in missingSkills)
            {
                suggestions.Add($"Consider adding experience with {skill} in your resume.");
            }

            return suggestions;
        }
    }
}
