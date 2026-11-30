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
                },
                new Contact
                {
                    Id = 11, Name = "Aleksandra", LastName = "Jankowska", Email = "aleksandra.jankowska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEO+BNij4hGBC91K7AFG9T/JVZ0yDhg4+Ua00xan3qaabF4cP7yfwNSJeUydx8Wt6Sw==",
                    CategoryId = 1, BusinessSubCategoryId = 3,
                    PhoneNumber = "+48 500 100 111", DateOfBirth = new DateOnly(1991, 4, 18)
                },
                new Contact
                {
                    Id = 12, Name = "Marcin", LastName = "Mazur", Email = "marcin.mazur@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEIsrqKoYw3KN3P8ocVGsAwNFPooH/AouHA2ekV4BpNY1stqe5jFejfAlep2V2h8pyw==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 112", DateOfBirth = new DateOnly(1987, 10, 3)
                },
                new Contact
                {
                    Id = 13, Name = "Natalia", LastName = "Krawczyk", Email = "natalia.krawczyk@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEDr9FI4Uoewr89TkX5yXMSSlifgonAHG5dxHORU3wTG6cSKpf14Ic9rQEIJ1C7Gnwg==",
                    CategoryId = 1, BusinessSubCategoryId = 2,
                    PhoneNumber = "+48 500 100 113", DateOfBirth = new DateOnly(1994, 1, 27)
                },
                new Contact
                {
                    Id = 14, Name = "Grzegorz", LastName = "Piotrowski", Email = "grzegorz.piotrowski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAELDDGILvBM0lBed+QK/LeM3yTY+KAg4hE5tVOmL/htcv6WLkoemyyUITNHf5oM+p3g==",
                    CategoryId = 3, OtherCategory = "Hydraulik",
                    PhoneNumber = "+48 500 100 114", DateOfBirth = new DateOnly(1979, 7, 12)
                },
                new Contact
                {
                    Id = 15, Name = "Karolina", LastName = "Grabowska", Email = "karolina.grabowska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEKT0AE6hUzIBkwaFoUSC6rvv/z8gnFToHKDd15nlr5qkyOETdVpmahSGgGfp9kCNKQ==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 115", DateOfBirth = new DateOnly(1999, 3, 9)
                },
                new Contact
                {
                    Id = 16, Name = "Rafał", LastName = "Pawłowski", Email = "rafal.pawlowski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEFoazRp8VUu1C7JctSnOQruxTosa4ue3h6ykmZS1PZnz80+7tbc6H76XB3CK9Zl+Ow==",
                    CategoryId = 1, BusinessSubCategoryId = 1,
                    PhoneNumber = "+48 500 100 116", DateOfBirth = new DateOnly(1983, 11, 30)
                },
                new Contact
                {
                    Id = 17, Name = "Ewa", LastName = "Michalska", Email = "ewa.michalska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEGsMZRT13CiEVhL+ReqPwAeL9JchdTO20weXx/FKUTbye27a16S08I79s3yGAOKWfQ==",
                    CategoryId = 3, OtherCategory = "Fryzjerka",
                    PhoneNumber = "+48 500 100 117", DateOfBirth = new DateOnly(1992, 6, 5)
                },
                new Contact
                {
                    Id = 18, Name = "Łukasz", LastName = "Król", Email = "lukasz.krol@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEHJzvwOlJZMGf++3aUXMO7tSZd+OLauP/7c3+94wkvR0Sech5l7hfCtZgAj1o0ed+A==",
                    CategoryId = 1, BusinessSubCategoryId = 2,
                    PhoneNumber = "+48 500 100 118", DateOfBirth = new DateOnly(1989, 9, 14)
                },
                new Contact
                {
                    Id = 19, Name = "Monika", LastName = "Wieczorek", Email = "monika.wieczorek@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEK1eyUFxwRrIeHwxqZqy56apMus0k0q2rz7LGJGIhh1zKALz219Bie9pVhh896SJiQ==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 119", DateOfBirth = new DateOnly(1996, 2, 22)
                },
                new Contact
                {
                    Id = 20, Name = "Adam", LastName = "Jabłoński", Email = "adam.jablonski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEAayXeaZCC9D+DWurZrs8NEjyDnzel7cmGCW33JRF+dJb7q5lGH+h8fAlUAgSm6RbQ==",
                    CategoryId = 1, BusinessSubCategoryId = 3,
                    PhoneNumber = "+48 500 100 120", DateOfBirth = new DateOnly(1981, 5, 8)
                },
                new Contact
                {
                    Id = 21, Name = "Dominika", LastName = "Wróbel", Email = "dominika.wrobel@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEAt5njxU81zclNps/MvHkmpyuZqUvZQuqfVjrp43Zsq2pXthRWnirZPUmxTvTEl/ug==",
                    CategoryId = 3, OtherCategory = "Księgowa",
                    PhoneNumber = "+48 500 100 121", DateOfBirth = new DateOnly(1990, 12, 19)
                },
                new Contact
                {
                    Id = 22, Name = "Sebastian", LastName = "Nowakowski", Email = "sebastian.nowakowski@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEMSuXvjYXEx36RfJZnLHV5gJE6RZNgdiOA4CYsdi+hjyuTEItID0I6CsIEGBAGSEbw==",
                    CategoryId = 2,
                    PhoneNumber = "+48 500 100 122", DateOfBirth = new DateOnly(1985, 8, 2)
                },
                new Contact
                {
                    Id = 23, Name = "Patrycja", LastName = "Majewska", Email = "patrycja.majewska@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEDZNUrQcXTiyfKKn4cLqUjb9JXbsZ7apJIPMBuiefedvnOCxm7xpvK3wKsuMmv9WtA==",
                    CategoryId = 1, BusinessSubCategoryId = 1,
                    PhoneNumber = "+48 500 100 123", DateOfBirth = new DateOnly(1997, 10, 11)
                });
        }
    }
}