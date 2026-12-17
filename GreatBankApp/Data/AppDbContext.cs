using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<BankAccount> BankAccounts { get; set; } = null!;

    public DbSet<BankTransaction> Transactions { get; set; } = null!;



    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Customer>(entity =>
    {
        entity.Property(c => c.Name)
            .HasColumnType("varchar(100)");

        entity.Property(c => c.City)
            .HasColumnType("varchar(50)");
    });

    modelBuilder.Entity<BankAccount>(entity =>
    {
        entity.HasKey(a => a.AccountId);

        entity.Property(a => a.Balance)
            .HasPrecision(12, 2);

        entity.Property(a => a.Status)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Active");
    });

    modelBuilder.Entity<BankTransaction>(entity =>
    {
        entity.HasKey(t => t.TransactionId);

        entity.Property(t => t.Amount)
            .HasPrecision(12, 2);

        entity.Property(t => t.TransactionType)
            .HasColumnType("varchar(20)");

        entity.Property(t => t.TransactionDate)
            .HasColumnType("datetime2");
    });

    modelBuilder.Entity<Customer>()
        .HasMany(c => c.BankAccounts)
        .WithOne(a => a.Customer)
        .HasForeignKey(a => a.CustomerId)
        .OnDelete(DeleteBehavior.NoAction);

    modelBuilder.Entity<BankAccount>()
        .HasMany(a => a.Transactions)
        .WithOne(t => t.BankAccount)
        .HasForeignKey(t => t.AccountId)
        .OnDelete(DeleteBehavior.NoAction);
}
}