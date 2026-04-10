using GymFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Data;

public class GymFlowDbContext : DbContext
{
    public GymFlowDbContext(DbContextOptions<GymFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Staff> Staffs => Set<Staff>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Prospect> Prospects => Set<Prospect>();
    public DbSet<ProspectFollowUp> ProspectFollowUps => Set<ProspectFollowUp>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<ClientAssignment> ClientAssignments => Set<ClientAssignment>();
    public DbSet<BiometricUser> BiometricUsers => Set<BiometricUser>();
    public DbSet<AttendanceLog> AttendanceLogs => Set<AttendanceLog>();
    public DbSet<GymVisit> GymVisits => Set<GymVisit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.GymName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Subdomain).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Plan).HasMaxLength(50).IsRequired();
            entity.HasIndex(x => x.Subdomain).IsUnique();
            entity.HasIndex(x => x.TenantId).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Role).HasMaxLength(30).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.Email }).IsUnique();
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.StaffType).IsRequired();
            entity.Property(x => x.Specialty).HasMaxLength(120);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Email).HasMaxLength(120);
            entity.HasIndex(x => new { x.TenantId, x.Email }).IsUnique().HasFilter("[Email] IS NOT NULL");
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Staffs)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(120);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.MemberCode).HasMaxLength(50).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.MemberCode }).IsUnique();
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Clients)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Prospect>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Email).HasMaxLength(120);
            entity.Property(x => x.Source).HasMaxLength(120);
            entity.Property(x => x.Notes).HasMaxLength(1000);
            entity.Property(x => x.Status).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.Email }).HasFilter("[Email] IS NOT NULL");
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Prospects)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ConvertedClient)
                .WithMany(x => x.ConvertedFromProspects)
                .HasForeignKey(x => x.ConvertedClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProspectFollowUp>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Outcome).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Notes).HasMaxLength(1000);
            entity.HasIndex(x => new { x.TenantId, x.ProspectId, x.FollowedUpOnUtc });
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.ProspectFollowUps)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Prospect)
                .WithMany(x => x.FollowUps)
                .HasForeignKey(x => x.ProspectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ReceptionStaff)
                .WithMany(x => x.ProspectFollowUps)
                .HasForeignKey(x => x.ReceptionStaffId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PlanName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.FeeAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.ClientId, x.IsActive });
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Client)
                .WithMany(x => x.Memberships)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClientAssignment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.TenantId, x.ClientId, x.StaffId, x.IsActive });
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.ClientAssignments)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Client)
                .WithMany(x => x.ClientAssignments)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Staff)
                .WithMany(x => x.ClientAssignments)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BiometricUser>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DeviceUserId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DeviceId).HasMaxLength(100);
            entity.HasIndex(x => new { x.TenantId, x.DeviceUserId }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.ClientId }).IsUnique();
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.BiometricUsers)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Client)
                .WithMany(x => x.BiometricUsers)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AttendanceLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DeviceUserId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DeviceId).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.DeviceUserId, x.PunchTimeUtc });
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.AttendanceLogs)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GymVisit>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DeviceId).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.ClientId, x.VisitTimeUtc });
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.GymVisits)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Client)
                .WithMany(x => x.GymVisits)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.SourceAttendanceLog)
                .WithOne(x => x.ProcessedVisit)
                .HasForeignKey<GymVisit>(x => x.SourceAttendanceLogId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
