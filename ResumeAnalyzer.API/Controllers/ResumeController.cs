using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using Microsoft.AspNetCore.Mvc;
using ResumeAnalyzer.API.Models;
using ResumeAnalyzer.Core.Entities;
using ResumeAnalyzer.Core.Services;
using ResumeAnalyzer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ResumeAnalyzer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly SkillDetectionService _skillService;
        private readonly AtsScoringService _atsService;
        private readonly ResumeSuggestionService _suggestionService;
        private readonly ResumeParserService _parserService;

        public ResumeController(AppDbContext context, SkillDetectionService skillService, AtsScoringService atsService, ResumeSuggestionService suggestionService, ResumeParserService parserService)
        {
            _context = context;
            _skillService = skillService;
            _atsService = atsService;
            _suggestionService = suggestionService;
            _parserService = parserService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not uploaded.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            // Extract text from PDF
            string extractedText = "";

            using (PdfReader reader = new PdfReader(filePath))
            using (PdfDocument pdfDoc = new PdfDocument(reader))
            {
                for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                {
                    extractedText += PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i));
                }
            }

            var resume = new Resume
            {
                FileName = file.FileName,
                UploadedAt = DateTime.Now,
                ExtractedText = extractedText
            };

            _context.Resumes.Add(resume);
            await _context.SaveChangesAsync();

            return Ok(resume);
        }

        [HttpGet("analyze/{id}")]
        public async Task<IActionResult> AnalyzeResume(int id)
        {
            var resume = await _context.Resumes.FindAsync(id);

            if (resume == null)
                return NotFound();

            var detectedSkills = _skillService.DetectSkills(resume.ExtractedText);

            return Ok(new
            {
                resume.FileName,
                skillsDetected = detectedSkills
            });
        }

        [HttpPost("match/{id}")]
        public async Task<IActionResult> MatchResume(int id, JobDescriptionRequest request)
        {
            var resume = await _context.Resumes.FindAsync(id);

            if (resume == null)
                return NotFound();

            var resumeSkills = _skillService.DetectSkills(resume.ExtractedText);

            var jobSkills = _skillService.DetectSkillsFromText(request.JobDescription);

            var score = _atsService.CalculateScore(resumeSkills, jobSkills);

            var missingSkills = jobSkills
                .Except(resumeSkills, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var suggestions = _suggestionService.GenerateSuggestions(missingSkills);

            return Ok(new
            {
                resume.FileName,
                resumeSkills,
                jobSkills,
                atsScore = score
            });
        }

        [HttpGet("parse/{id}")]
        public async Task<IActionResult> ParseResume(int id)
        {
            var resume = await _context.Resumes.FindAsync(id);

            if (resume == null)
                return NotFound();

            var text = resume.ExtractedText;

            var name = _parserService.ExtractName(text);
            var email = _parserService.ExtractEmail(text);
            var phone = _parserService.ExtractPhone(text);

            return Ok(new
            {
                resume.FileName,
                name,
                email,
                phone
            });
        }

        [HttpPost("full-analysis")]
        public async Task<IActionResult> FullAnalysis(ResumeAnalysisRequest request)
        {
            var resume = await _context.Resumes.FindAsync(request.ResumeId);

            if (resume == null)
                return NotFound();

            var text = resume.ExtractedText;

            // Parse basic info
            var name = _parserService.ExtractName(text);
            var email = _parserService.ExtractEmail(text);
            var phone = _parserService.ExtractPhone(text);

            // Detect resume skills
            var resumeSkills = _skillService.DetectSkills(text);

            // Detect job skills
            var jobSkills = _skillService.DetectSkillsFromText(request.JobDescription);

            // Calculate ATS score
            var score = _atsService.CalculateScore(resumeSkills, jobSkills);

            var matchedSkills = skills
                .Where(skill =>
                resumeText.Contains(skill.ToLower()) &&
                jobDescription.Contains(skill.ToLower()))
                .ToList();

            // Missing skills
            var missingSkills = jobSkills
                .Except(resumeSkills, StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Suggestions
            var suggestions = _suggestionService.GenerateSuggestions(missingSkills);

            var analysis = new Core.Entities.ResumeAnalysis
            {
                ResumeId = resume.Id,
                AtsScore = score,
                MissingSkills = string.Join(",", missingSkills),
                Suggestions = string.Join(",", suggestions),
                CreatedAt = DateTime.Now
            };

            _context.ResumeAnalyses.Add(analysis);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                resume.FileName,
                name,
                email,
                phone,
                skills = resumeSkills,
                atsScore = score,
                missingSkills,
                suggestions
            });
        }

        [HttpGet("analysis-history")]
        public async Task<IActionResult> GetAnalysisHistory()
        {
            var history = await _context.ResumeAnalyses
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    x.ResumeId,
                    x.AtsScore,
                    x.MissingSkills,
                    x.Suggestions,
                    x.CreatedAt
                })
                .ToListAsync();

            return Ok(history);
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetResumes()
        {
            var resumes = await _context.Resumes
                .Select(r => new
                {
                    r.Id,
                    r.FileName,
                    r.UploadedAt
                })
                .ToListAsync();

            return Ok(resumes);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResume(int id)
        {
            var resume = await _context.Resumes.FindAsync(id);

            if (resume == null)
                return NotFound();

            _context.Resumes.Remove(resume);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Resume deleted successfully" });
        }
    }

}
