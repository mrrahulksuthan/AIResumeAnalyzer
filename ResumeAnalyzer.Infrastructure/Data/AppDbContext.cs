using Microsoft.EntityFrameworkCore;
using ResumeAnalyzer.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Resume> Resumes { get; set; }
        public DbSet<ResumeAnalysis> ResumeAnalyses { get; set; }
    }
}
