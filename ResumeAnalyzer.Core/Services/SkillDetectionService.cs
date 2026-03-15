using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ResumeAnalyzer.Core.Services
{
    public class SkillDetectionService
    {
        private readonly List<string> _skills = new()
        {
            "C#", ".NET", "ASP.NET", "React", "Angular",
            "SQL", "SQL Server", "Azure", "AWS",
            "JavaScript", "TypeScript", "Python",
            "Docker", "Kubernetes", "Microservices"
        };

        public List<string> DetectSkills(string resumeText)
        {
            var detectedSkills = new List<string>();

            foreach (var skill in _skills)
            {
                if (Regex.IsMatch(resumeText, $@"\b{Regex.Escape(skill)}\b", RegexOptions.IgnoreCase))
                {
                    detectedSkills.Add(skill);
                }
            }

            return detectedSkills;
        }

        public List<string> DetectSkillsFromText(string text)
        {
            var detectedSkills = new List<string>();

            foreach (var skill in _skills)
            {
                if (text.Contains(skill, StringComparison.OrdinalIgnoreCase))
                {
                    detectedSkills.Add(skill);
                }
            }

            return detectedSkills;
        }
    }
}
