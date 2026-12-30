using EnterpriseDataHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Data
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using IServiceScope scope = services.CreateScope();
            EnterpriseDataHubDbContext context = scope.ServiceProvider
                .GetRequiredService<EnterpriseDataHubDbContext>();

            // 1. Automatically create DB and apply any pending EF Core migrations
            await context.Database.MigrateAsync();

            // 2. Seed default Suppliers if empty
            if (!await context.Suppliers.AnyAsync())
            {
                List<Supplier> suppliers = new List<Supplier>
                {
                    new Supplier
                    {
                        SupplierName = "ABC Suppliers",
                        SupplierCode = "SUP001",
                        CreatedDate = DateTime.UtcNow
                    },
                    new Supplier
                    {
                        SupplierName = "XYZ Logistics",
                        SupplierCode = "SUP002",
                        CreatedDate = DateTime.UtcNow
                    }
                };

                context.Suppliers.AddRange(suppliers);
                await context.SaveChangesAsync();
            }

            // 3. Seed default Purchase Order Workflow & Threshold Stages if empty
            if (!await context.WorkflowDefinitions.AnyAsync())
            {
                WorkflowDefinition poWorkflow = new WorkflowDefinition
                {
                    WorkflowName = "Purchase Order Approval",
                    EntityType = "PurchaseOrder",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    Stages = new List<WorkflowStage>
                    {
                        new WorkflowStage
                        {
                            SequenceOrder = 1,
                            StageName = "Department Manager Review",
                            ApproverRole = "Department Manager",
                            MinAmountThreshold = 0.00m,
                            EscalationHours = 24
                        },
                        new WorkflowStage
                        {
                            SequenceOrder = 2,
                            StageName = "Financial Manager Review",
                            ApproverRole = "Financial Manager",
                            MinAmountThreshold = 25000.00m,
                            EscalationHours = 24
                        },
                        new WorkflowStage
                        {
                            SequenceOrder = 3,
                            StageName = "Director Sign-Off",
                            ApproverRole = "Director",
                            MinAmountThreshold = 75000.00m,
                            EscalationHours = 12
                        }
                    }
                };

                context.WorkflowDefinitions.Add(poWorkflow);
                await context.SaveChangesAsync();
            }
        }
    }
}
