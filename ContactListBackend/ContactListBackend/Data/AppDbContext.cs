using Microsoft.EntityFrameworkCore;
using ContactListBackend.Entities;

namespace ContactListBackend.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<BusinessSubCategory> BusinessSubCategories => Set<BusinessSubCategory>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PostgreSQL nie przesuwa licznika Id po wstawieniu danych z HasData (mają Id wpisane ręcznie),
            // dlatego nowe rekordy numerujemy od 100, żeby nie zderzyły się z danymi startowymi.
            modelBuilder.Entity<Contact>().Property(c => c.Id).HasIdentityOptions(startValue: 100);
            modelBuilder.Entity<Category>().Property(c => c.Id).HasIdentityOptions(startValue: 100);
            modelBuilder.Entity<BusinessSubCategory>().Property(s => s.Id).HasIdentityOptions(startValue: 100);

            modelBuilder.Entity<Contact>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Contact>()
                .HasOne(c => c.BusinessSubCategory)
                .WithMany()
                .HasForeignKey(c => c.BusinessSubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contact>()
                .HasOne(c => c.Category)
                .WithMany()
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Business" },
                new Category { Id = 2, Name = "Personal" },
                new Category { Id = 3, Name = "Other" });

            modelBuilder.Entity<BusinessSubCategory>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<BusinessSubCategory>().HasData(
                new BusinessSubCategory { Id = 1, Name = "Boss" },
                new BusinessSubCategory { Id = 2, Name = "Client" },
                new BusinessSubCategory { Id = 3, Name = "Employee" });

            modelBuilder.Entity<Contact>().HasData(
                new Contact
                {
                    Id = 1, Name = "Anna", LastName = "Kowalska", Email = "anna.kowalska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEJbOtJsxO8A3M7xl1iwReO8GnMyiQoqZvt1OdOOMYGZpmaiUGJxMvo7Q06l0V5QPvQ==",
                    CategoryId = 1, BusinessSubCategoryId = 1,
                    PhoneNumber = "+48 500 100 101", DateOfBirth = new DateOnly(1985, 3, 14)
                },
                new Contact
                {
                    Id = 2, Name = "Piotr", LastName = "Nowak", Email = "piotr.nowak@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAECjkVObNYpbIFEIzXedRw3MZdPqrFcutz9FwPxLDyzZSU8uxymrImPV+ZjRSn6C1Mg==",
                    CategoryId = 1, BusinessSubCategoryId = 2,
                    PhoneNumber = "+48 500 100 102", DateOfBirth = new DateOnly(1990, 7, 2)
                },
                new Contact
                {
                    Id = 3, Name = "Katarzyna", LastName = "Wiśniewska", Email = "katarzyna.wisniewska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEEFZSP6yEzw3K43gIef7CEgaJglapalv2UWVFRkhQwx8p0BPizYWyaQe5IhZNghUyA==",
                    CategoryId = 1, BusinessSubCategoryId = 3,
                    PhoneNumber = "+48 500 100 103", DateOfBirth = new DateOnly(1996, 11, 23)
                },
                new Contact
                {
                    Id = 4, Name = "Tomasz", LastName = "Wójcik", Email = "tomasz.wojcik@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEMMTuL2PEkxrIclFCs8MapTUXx4apUc4otXPXBc9hI+352hrlINYE4m2we0THMYI3A==",
                    CategoryId = 1, BusinessSubCategoryId = 2,
                    PhoneNumber = "+48 500 100 104", DateOfBirth = new DateOnly(1978, 1, 9)
                },
                new Contact
                {
                    Id = 5, Name = "Magdalena", LastName = "Kamińska", Email = "magdalena.kaminska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAELPGcRyl3dSv8I6VQAbIShC9mE5x7uiwVT4igfowCqAMCpmzUL9M2Fjag9gJ2AKClA==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 105", DateOfBirth = new DateOnly(2000, 5, 30)
                },
                new Contact
                {
                    Id = 6, Name = "Michał", LastName = "Lewandowski", Email = "michal.lewandowski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEJXN8D4eZVYTeuIxtZ4xhn9QMbJmaxjaQRcWoHVESNDWg9/bYK9MaB6bV+sxXZZ5Sg==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 106", DateOfBirth = new DateOnly(1993, 9, 17)
                },
                new Contact
                {
                    Id = 7, Name = "Agnieszka", LastName = "Zielińska", Email = "agnieszka.zielinska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEDQJK5Ex9ctPRBLEtcgb5V+mNPXnH13/EMuU66MEKHx9VPEPR/NdygnUmO8UxRDOXg==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 107", DateOfBirth = new DateOnly(1988, 12, 4)
                },
                new Contact
                {
                    Id = 8, Name = "Paweł", LastName = "Szymański", Email = "pawel.szymanski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEKvaZNNMRaOPFJottlQV5duzugjvxhtpbJQOdTKetSuZChaQXdvnLa6TMic9CSp4/Q==",
                    CategoryId = 3, OtherCategory = "Sąsiad",
                    PhoneNumber = "+48 500 100 108", DateOfBirth = new DateOnly(1982, 6, 21)
                },
                new Contact
                {
                    Id = 9, Name = "Joanna", LastName = "Dąbrowska", Email = "joanna.dabrowska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEAwwvK4f0z7T5/4mSSqmSoWB9q4vKjTaAuxyEZOFOFSL8SH53KBnVtEFzUNqqpimOQ==",
                    CategoryId = 3, OtherCategory = "Lekarz",
                    PhoneNumber = "+48 500 100 109", DateOfBirth = new DateOnly(1975, 2, 11)
                },
                new Contact
                {
                    Id = 10, Name = "Krzysztof", LastName = "Kozłowski", Email = "krzysztof.kozlowski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEK5P4DxWWh2XD424+dTRTdVRETV9QbLwKT+KYf00ln0Lq6KevGtkDWcRNEUqZKXdFg==",
                    CategoryId = 3, OtherCategory = "Trener",
                    PhoneNumber = "+48 500 100 110", DateOfBirth = new DateOnly(1998, 8, 8)
                });
        }
    }
}