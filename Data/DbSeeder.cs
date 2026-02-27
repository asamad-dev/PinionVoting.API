using Microsoft.EntityFrameworkCore;
using PinionVoting.API.Models;

namespace PinionVoting.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(VotingDbContext context)
    {
        // Check if already seeded
        if (await context.Bills.AnyAsync())
        {
            return; // Database already seeded
        }

        // Seed Bills
        var bills = new List<Bill>
        {
            new()
            {
                Title = "Infrastructure Investment Act 2026",
                Description = "Federal funding for roads, bridges, and broadband infrastructure across the nation",
                IsActive = true
            },
            new()
            {
                Title = "Climate Action and Clean Energy Act",
                Description = "Renewable energy incentives, carbon reduction targets, and green infrastructure investment",
                IsActive = true
            },
            new()
            {
                Title = "Universal Healthcare Access Act",
                Description = "Expand healthcare coverage and reduce prescription drug costs for all citizens",
                IsActive = true
            },
            new()
            {
                Title = "Education Funding and Reform Act",
                Description = "Increase federal education funding and modernize school infrastructure",
                IsActive = true
            }
        };

        context.Bills.AddRange(bills);
        await context.SaveChangesAsync();

        // Seed Bill Options (Yes/No/Abstain for each bill)
        foreach (var bill in bills)
        {
            var options = new List<BillOption>
            {
                new() { BillId = bill.BillId, OptionText = "Yes", DisplayOrder = 1 },
                new() { BillId = bill.BillId, OptionText = "No", DisplayOrder = 2 },
                new() { BillId = bill.BillId, OptionText = "Abstain", DisplayOrder = 3 }
            };

            context.BillOptions.AddRange(options);
        }

        await context.SaveChangesAsync();
    }
}
