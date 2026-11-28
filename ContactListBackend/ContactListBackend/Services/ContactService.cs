using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ContactListBackend.Data;
using ContactListBackend.Dtos;
using ContactListBackend.Entities;
using ContactListBackend.Exceptions;

namespace ContactListBackend.Services
{
    public class ContactService(AppDbContext db, IPasswordHasher<Contact> passwordHasher) : IContactService
    {
        // Stałe Id kategorii z danych startowych, na których opierają się reguły podkategorii.
        private const int BusinessCategoryId = 1;
        private const int OtherCategoryId = 3;

        public async Task<PagedResultDto<ContactListItemDto>> GetPageAsync(PaginationQueryDto query)
        {
            var totalCount = await db.Contacts.CountAsync();

            // Sortowanie nazwisko → imię → Id daje stałą kolejność między stronami.
            // Skip pomija poprzednie strony, Take bierze jedną (OFFSET i LIMIT w SQL).
            var items = await db.Contacts
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new ContactListItemDto(c.Id, c.Name, c.LastName, c.Email, c.Category.Name))
                .ToListAsync();

            // Zaokrąglamy w górę, bo niepełna ostatnia strona też jest stroną (np. 45 rekordów po 20 = 3 strony).
            var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

            return new PagedResultDto<ContactListItemDto>(items, query.Page, query.PageSize, totalCount, totalPages);
        }

        public async Task<ContactDetailsDto> GetByIdAsync(long id)
        {
            return await db.Contacts
                .Where(c => c.Id == id)
                .Select(c => new ContactDetailsDto(
                    c.Id,
                    c.Name,
                    c.LastName,
                    c.Email,
                    c.PhoneNumber,
                    c.DateOfBirth,
                    c.CategoryId,
                    c.Category.Name,
                    c.BusinessSubCategoryId,
                    c.BusinessSubCategory != null ? c.BusinessSubCategory.Name : null,
                    c.OtherCategory))
                // OrDefault zwraca null, gdy kontaktu nie ma, zamiast rzucać wyjątek jak FirstAsync.
                // ?? przy null rzuca nasz NotFoundException, który handler zamienia na 404.
                .FirstOrDefaultAsync()
                ?? throw new NotFoundException("Nie znaleziono kontaktu.");
        }

        public async Task<ContactDetailsDto> CreateAsync(CreateContactDto dto)
        {
            await ValidateAsync(dto, null);

            var contact = new Contact
            {
                Name = dto.Name.Trim(),
                LastName = dto.LastName.Trim(),
                Email = NormalizeEmail(dto.Email),
                PhoneNumber = dto.PhoneNumber.Trim(),
                // W DTO data jest nullowalna, w encji nie. Brak daty odrzucił już [Required],
                // więc ! ucisza ostrzeżenie kompilatora, a .Value wyciąga samą datę.
                DateOfBirth = dto.DateOfBirth!.Value,
                CategoryId = dto.CategoryId,
                BusinessSubCategoryId = dto.BusinessSubCategoryId,
                OtherCategory = string.IsNullOrWhiteSpace(dto.OtherCategory) ? null : dto.OtherCategory.Trim()
            };
            // Do bazy trafia tylko hash hasła z losową solą, samo hasło nigdzie nie jest zapisywane.
            contact.PasswordHash = passwordHasher.HashPassword(contact, dto.Password);

            db.Contacts.Add(contact);
            await db.SaveChangesAsync();

            return await GetByIdAsync(contact.Id);
        }

        public async Task UpdateAsync(long id, UpdateContactDto dto)
        {
            var contact = await db.Contacts.FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new NotFoundException("Nie znaleziono kontaktu.");

            await ValidateAsync(dto, id);

            contact.Name = dto.Name.Trim();
            contact.LastName = dto.LastName.Trim();
            contact.Email = NormalizeEmail(dto.Email);
            contact.PhoneNumber = dto.PhoneNumber.Trim();
            contact.DateOfBirth = dto.DateOfBirth!.Value;
            contact.CategoryId = dto.CategoryId;
            contact.BusinessSubCategoryId = dto.BusinessSubCategoryId;
            contact.OtherCategory = string.IsNullOrWhiteSpace(dto.OtherCategory) ? null : dto.OtherCategory.Trim();

            // Hasło zmieniamy tylko wtedy, gdy podano nowe.
            if (!string.IsNullOrEmpty(dto.Password))
                contact.PasswordHash = passwordHasher.HashPassword(contact, dto.Password);

            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var deleted = await db.Contacts.Where(c => c.Id == id).ExecuteDeleteAsync();
            if (deleted == 0)
                throw new NotFoundException("Nie znaleziono kontaktu.");
        }

        // Reguły biznesowe dla tworzenia i edycji; przy złamaniu rzuca wyjątek obsługiwany przez handler.
        // exceptContactId pozwala przy edycji pominąć własny email kontaktu.
        private async Task ValidateAsync(ContactWriteDto dto, long? exceptContactId)
        {
            var normalizedEmail = NormalizeEmail(dto.Email);
            if (await db.Contacts.AnyAsync(c => c.Email == normalizedEmail && c.Id != exceptContactId))
                throw new ConflictException("Email jest już zajęty.");

            if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
                throw new BusinessRuleException("Wybrana kategoria nie istnieje.");

            if (dto.CategoryId != BusinessCategoryId && dto.BusinessSubCategoryId is not null)
                throw new BusinessRuleException("Podkategorię ze słownika można wybrać tylko dla kategorii służbowej.");

            if (dto.CategoryId != OtherCategoryId && !string.IsNullOrWhiteSpace(dto.OtherCategory))
                throw new BusinessRuleException("Własną podkategorię można wpisać tylko dla kategorii „inny”.");

            if (dto.BusinessSubCategoryId is int subCategoryId
                && !await db.BusinessSubCategories.AnyAsync(s => s.Id == subCategoryId))
                throw new BusinessRuleException("Wybrana podkategoria nie istnieje.");

            if (dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
                throw new BusinessRuleException("Data urodzenia nie może być z przyszłości.");
        }

        // PostgreSQL rozróżnia wielkość liter, więc email zapisujemy i porównujemy małymi literami.
        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
