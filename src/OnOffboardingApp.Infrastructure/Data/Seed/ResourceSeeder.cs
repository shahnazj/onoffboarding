using Microsoft.EntityFrameworkCore;
using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Infrastructure.Data.Seed
{
    public static class ResourceSeeder
    {
        public static void SeedResources(ModelBuilder modelBuilder)
        {
            var now = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var Resources = new[]
            {
                new Core.Domain.Entities.Resource { Id = 1, Name = "Office 365", Category = "Productivity", Description = "Microsoft Office 365 suite", DisplayOrder = 1, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 2, Name = "CreditSafe", Category = "Finance", Description = "Credit information and company data", DisplayOrder = 2, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 3, Name = "UC", Category = "Finance", Description = "Credit information service", DisplayOrder = 3, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 4, Name = "Coface", Category = "Finance", Description = "Credit insurance", DisplayOrder = 4, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 5, Name = "Allianz", Category = "Finance", Description = "Insurance services", DisplayOrder = 5, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 6, Name = "HubSpot", Category = "CRM", Description = "Customer relationship management", DisplayOrder = 6, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 7, Name = "Scrive", Category = "Document Management", Description = "Electronic signature", DisplayOrder = 7, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 8, Name = "Metabase", Category = "Analytics", Description = "Business intelligence", DisplayOrder = 8, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 9, Name = "Zapier", Category = "Automation", Description = "Workflow automation", DisplayOrder = 9, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 10, Name = "Databox", Category = "Analytics", Description = "KPI dashboard", DisplayOrder = 10, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 11, Name = "Ekopost", Category = "Communication", Description = "Email service", DisplayOrder = 11, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 12, Name = "Keeros", Category = "Finance", Description = "Accounting Resource", DisplayOrder = 12, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 13, Name = "Norde Corp. Netbank", Category = "Finance", Description = "Corporate banking", DisplayOrder = 13, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 14, Name = "Finansia App", Category = "Internal", Description = "Internal app", DisplayOrder = 14, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 15, Name = "Fortnox Integration", Category = "Finance", Description = "Accounting integration", DisplayOrder = 15, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 16, Name = "Fortnox", Category = "Finance", Description = "Accounting Resource", DisplayOrder = 16, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 17, Name = "Rival (AgeraPay)", Category = "Finance", Description = "Payment processing", DisplayOrder = 17, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 18, Name = "Google Ads", Category = "Marketing", Description = "Online advertising", DisplayOrder = 18, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 19, Name = "Facebook Pages", Category = "Marketing", Description = "Social media pages", DisplayOrder = 19, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 20, Name = "Instagram Business", Category = "Marketing", Description = "Instagram business", DisplayOrder = 20, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 21, Name = "Zendesk", Category = "Support", Description = "Customer support", DisplayOrder = 21, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 22, Name = "Intercom", Category = "Support", Description = "Customer messaging", DisplayOrder = 22, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 23, Name = "Tellit Växel / Telefoni", Category = "Communication", Description = "Phone Resource", DisplayOrder = 23, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 24, Name = "Bria Teams", Category = "Communication", Description = "VoIP platform", DisplayOrder = 24, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 25, Name = "Tellit Tech (Telefoni)", Category = "Communication", Description = "Technical phone", DisplayOrder = 25, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 26, Name = "Dinumero", Category = "Communication", Description = "Virtual phone numbers", DisplayOrder = 26, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 27, Name = "Servebolt", Category = "Infrastructure", Description = "Web hosting", DisplayOrder = 27, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 28, Name = "Azure", Category = "Infrastructure", Description = "Microsoft cloud platform", DisplayOrder = 28, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 29, Name = "Heroku", Category = "Infrastructure", Description = "Cloud application platform", DisplayOrder = 29, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 30, Name = "Hightouch", Category = "Data", Description = "Data synchronization", DisplayOrder = 30, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 31, Name = "finansia.se (WordPress)", Category = "Website", Description = "Company website", DisplayOrder = 31, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 32, Name = "Teamtailor", Category = "HR", Description = "Recruitment platform", DisplayOrder = 32, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 33, Name = "KÄK", Category = "Internal", Description = "Internal Resource", DisplayOrder = 33, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 34, Name = "Callmaker", Category = "Communication", Description = "Call management", DisplayOrder = 34, IsActive = true, RequiresAdminSetup = true, CreatedAt = now },
                new Core.Domain.Entities.Resource { Id = 35, Name = "Keeros faktura scanner", Category = "Finance", Description = "Invoice scanning", DisplayOrder = 35, IsActive = true, RequiresAdminSetup = true, CreatedAt = now }
            };

            modelBuilder.Entity<Core.Domain.Entities.Resource>().HasData(Resources);
        }
    }
}