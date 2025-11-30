
using Microsoft.EntityFrameworkCore;
using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Infarstructure.DatabaseContext
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {

            // Categories
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "دراسات وأبحاث", CreatedAt = DateTime.UtcNow },
                    new Category {  Name = "تقارير", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "تحليلات", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "ملخصات", CreatedAt = DateTime.UtcNow },
                    new Category { Name = "ترجمات", CreatedAt = DateTime.UtcNow }
                );
            }

            // Contributors
            if (!context.Contributors.Any())
            {
                context.Contributors.AddRange(
                    new Contributor {  Name = "د. أحمد علي", Specialization = "استراتيجي", CreatedAt = DateTime.UtcNow },
                    new Contributor { Name = "م. ليلى حسن", Specialization = "باحثة اقتصادية", CreatedAt = DateTime.UtcNow },
                    new Contributor { Name = "د. سامي محمد", Specialization = "محلل سياسي", CreatedAt = DateTime.UtcNow }
                );
            }

            context.SaveChanges();
        }
    }
}