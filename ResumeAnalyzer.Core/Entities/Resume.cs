using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeAnalyzer.Core.Entities
{
    public class Resume
    {
        public int Id { get; set; }

        public string FileName { get; set; }

        public string ExtractedText { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}
