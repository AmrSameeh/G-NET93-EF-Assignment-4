using Microsoft.EntityFrameworkCore;
using NationalBankManagement.Entities;
using System.Reflection.Emit;

namespace NationalBankManagement.Data;

public class BankDbContext : DbContext
{
    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Manager> Managers => Set<Manager>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<CustomerAccount> CustomerAccounts
        => Set<CustomerAccount>();

    public DbSet<BankTransaction> Transactions
        => Set<BankTransaction>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=.;Database=NationalBankDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);



        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(b => b.Code);

            entity.Property(b => b.Code)
                .HasMaxLength(10);

            entity.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(b => b.Address)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(b => b.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);
        });


        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.FullName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(m => m.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(m => m.BranchCode)
                .IsUnique();

            entity.HasOne(m => m.Branch)
                .WithOne(b => b.Manager)
                .HasForeignKey<Manager>(m => m.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
        });



        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.NationalId)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(c => c.NationalId)
                .IsUnique();

            entity.Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(c => c.CustomerType)
                .HasConversion<string>()
                .HasMaxLength(20);
        });



        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.AccountNumber);

            entity.Property(a => a.AccountNumber)
                .HasMaxLength(30);

            entity.Property(a => a.CurrentBalance)
                .HasColumnType("decimal(18,2)");

            entity.Property(a => a.AccountType)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
        });



        modelBuilder.Entity<CustomerAccount>(entity =>
        {
            entity.HasKey(ca => new
            {
                ca.CustomerId,
                ca.AccountNumber
            });

            entity.Property(ca => ca.OwnershipType)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(ca => ca.AccountStatus)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber)
                .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<BankTransaction>(entity =>
        {
            entity.HasKey(t => t.TransactionNumber);

            entity.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            entity.Property(t => t.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(t => t.Note)
                .HasMaxLength(300);

            entity.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<Branch>().HasData(
            new Branch
            {
                Code = "BR001",
                Name = "Cairo Main Branch",
                Address = "Nasr City, Cairo",
                PhoneNumber = "0223456789"
            },
            new Branch
            {
                Code = "BR002",
                Name = "Alexandria Branch",
                Address = "Alexandria",
                PhoneNumber = "0345678901"
            }
        );

        modelBuilder.Entity<Manager>().HasData(
            new Manager
            {
                Id = 1,
                FullName = "Ahmed Mohamed",
                Email = "ahmed@bank.com",
                PhoneNumber = "01012345678",
                HireDate = new DateTime(2020, 1, 1),
                BranchCode = "BR001"
            },
            new Manager
            {
                Id = 2,
                FullName = "Mohamed Ali",
                Email = "mohamed@bank.com",
                PhoneNumber = "01112345678",
                HireDate = new DateTime(2021, 1, 1),
                BranchCode = "BR002"
            }
        );
    }
}