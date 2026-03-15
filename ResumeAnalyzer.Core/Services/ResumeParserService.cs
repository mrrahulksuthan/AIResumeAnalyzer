using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ResumeAnalyzer.Core.Services
{
    public class ResumeParserService
    {
        public string ExtractEmail(string text)
        {
            var match = Regex.Match(text, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}");
            return match.Success ? match.Value : "";
        }

        public string ExtractPhone(string text)
        {
            var match = Regex.Match(text, @"\+?\d[\d\s-]{8,}\d");
            return match.Success ? match.Value : "";
        }

        public string ExtractName(string text)
        {
            var lines = text.Split('\n');

            foreach (var line in lines)
            {
                if (line.Length > 2 && line.Length < 40)
                {
                    if (!line.Contains("@") && !line.Any(char.IsDigit))
                    {
                        return line.Trim();
                    }
                }
            }

            return "";
        }
    }
}
