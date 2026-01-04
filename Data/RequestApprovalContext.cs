using Microsoft.EntityFrameworkCore;
using RequestApprovalApi.Models;

namespace RequestApprovalApi.Data;

public class RequestApprovalContext : DbContext
{
    public RequestApprovalContext(DbContextOptions<RequestApprovalContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RequestItem> Requests => Set<RequestItem>();
    public DbSet<RequestApprovalHistory> RequestApprovalHistories => Set<RequestApprovalHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<RequestItem>()
            .HasOne(r => r.Creator)
            .WithMany(u => u.Requests)
            .HasForeignKey(r => r.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RequestApprovalHistory>()
            .HasOne(h => h.Request)
            .WithMany(r => r.Histories)
            .HasForeignKey(h => h.RequestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RequestApprovalHistory>()
            .HasOne(h => h.Approver)
            .WithMany()
            .HasForeignKey(h => h.ApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "assy_g3", PasswordHash = "123456", Department = "ASSY", Level = "G3", Role = "ASSY_G3" },
            new User { UserId = 2, Username = "assy_g4", PasswordHash = "123456", Department = "ASSY", Level = "G4", Role = "ASSY_G4" },
            new User { UserId = 3, Username = "mfe_g5", PasswordHash = "123456", Department = "MFE", Level = "G5", Role = "MFE_G5" },
            new User { UserId = 4, Username = "mfe_pic", PasswordHash = "123456", Department = "MFE", Level = "PIC", Role = "MFE_PIC" },
            new User { UserId = 5, Username = "admin", PasswordHash = "123456", Department = "ADMIN", Level = "ADMIN", Role = "ADMIN" }
        );

        modelBuilder.Entity<RequestItem>().HasData(
            new RequestItem
            {
                Id = 1,
                MucDich = "Yeu cau mua linh kien",
                PhongBan = "ASSY",
                NoiDung = "Can mua linh kien phuc vu san xuat thang 1",
                CreatedBy = 1,
                CreatedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CurrentStep = "G4_ASSY",
                Status = "CREATED"
            }
        );

        modelBuilder.Entity<RequestApprovalHistory>().HasData(Array.Empty<RequestApprovalHistory>());
    }
}
