using EnterpriseDataHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Data
{
    public class EnterpriseDataHubDbContext : DbContext
    {
        public EnterpriseDataHubDbContext(
            DbContextOptions<EnterpriseDataHubDbContext> options)
            : base(options)
        {
        }

        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<SupplierTransaction> SupplierTransactions => Set<SupplierTransaction>();

        public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
        public DbSet<WorkflowStage> WorkflowStages => Set<WorkflowStage>();
        public DbSet<WorkflowInstance> WorkflowInstances => Set<WorkflowInstance>();
        public DbSet<WorkflowActionLog> WorkflowActionLogs => Set<WorkflowActionLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Existing Supplier & Transaction constraints (preserved!)
            modelBuilder.Entity<Supplier>()
                .HasIndex(s => s.SupplierCode)
                .IsUnique();

            modelBuilder.Entity<SupplierTransaction>()
                .HasIndex(t => new { t.SupplierID, t.TransactionReference })
                .IsUnique();

            modelBuilder.Entity<SupplierTransaction>()
                .HasOne(t => t.Supplier)
                .WithMany(s => s.Transactions)
                .HasForeignKey(t => t.SupplierID)
                .OnDelete(DeleteBehavior.Restrict);

            // Enterprise Workflow Engine relationships
            modelBuilder.Entity<WorkflowStage>()
                .HasOne(s => s.WorkflowDefinition)
                .WithMany(d => d.Stages)
                .HasForeignKey(s => s.WorkflowDefinitionID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkflowInstance>()
                .HasOne(i => i.WorkflowDefinition)
                .WithMany(d => d.Instances)
                .HasForeignKey(i => i.WorkflowDefinitionID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkflowInstance>()
                .HasOne(i => i.CurrentStage)
                .WithMany()
                .HasForeignKey(i => i.CurrentStageID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkflowActionLog>()
                .HasOne(l => l.WorkflowInstance)
                .WithMany(i => i.ActionLogs)
                .HasForeignKey(l => l.WorkflowInstanceID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkflowActionLog>()
                .HasOne(l => l.WorkflowStage)
                .WithMany()
                .HasForeignKey(l => l.WorkflowStageID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
