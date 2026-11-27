using ContactListBackend.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ContactListBackend.Data;
using ContactListBackend.Dtos;
using ContactListBackend.Entities;

namespace ContactListBackend.Services
{
    public class ContactService(AppDbContext db, IPasswordHasher<Contact> passwordHasher) : IContactService
    {
        private const int BusinessCategoryId = 1;
        private const int OtherCategoryId = 3;

        public async Task<PagedResultDto<ContactListItemDto>> GetPageAsync(PaginationQueryDto query)
        {
            var totalCount = await db.Contacts.CountAsync();

            var items = await db.Contacts
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new ContactListItemDto(c.Id, c.Name, c.LastName, c.Email, c.Category.Name))
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

            return new PagedResultDto<ContactListItemDto>(items, query.Page, query.PageSize, totalCount, totalPages);
        }

        public async Task<ContactDetailsDto?> GetByIdAsync(long id)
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
                .FirstOrDefaultAsync();
        }

        public async Task<ContactOperationResult> CreateAsync(CreateContactDto dto)
        {
            var validationStatus = await ValidateAsync(dto, null);
            if (validationStatus != ContactOperationStatus.Success)
                return new ContactOperationResult(validationStatus);

            var contact = new Contact
            {
                Name = dto.Name.Trim(),
                LastName = dto.LastName.Trim(),
                Email = NormalizeEmail(dto.Email),
                PhoneNumber = dto.PhoneNumber.Trim(),
                DateOfBirth = dto.DateOfBirth!.Value,
                CategoryId = dto.CategoryId
            };
            ApplySubCategory(contact, dto);
            contact.PasswordHash = passwordHasher.HashPassword(contact, dto.Password);

            db.Contacts.Add(contact);
            await db.SaveChangesAsync();

            return new ContactOperationResult(ContactOperationStatus.Success, await GetByIdAsync(contact.Id));
        }

        public async Task<ContactOperationStatus> UpdateAsync(long id, UpdateContactDto dto)
        {
            var contact = await db.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact is null)
                return ContactOperationStatus.NotFound;

            var validationStatus = await ValidateAsync(dto, id);
            if (validationStatus != ContactOperationStatus.Success)
                return validationStatus;

            contact.Name = dto.Name.Trim();
            contact.LastName = dto.LastName.Trim();
            contact.Email = NormalizeEmail(dto.Email);
            contact.PhoneNumber = dto.PhoneNumber.Trim();
            contact.DateOfBirth = dto.DateOfBirth!.Value;
            contact.CategoryId = dto.CategoryId;
            ApplySubCategory(contact, dto);

            if (!string.IsNullOrEmpty(dto.Password))
                contact.PasswordHash = passwordHasher.HashPassword(contact, dto.Password);

            await db.SaveChangesAsync();
            return ContactOperationStatus.Success;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await db.Contacts.Where(c => c.Id == id).ExecuteDeleteAsync() > 0;
        }

        private async Task<ContactOperationStatus> ValidateAsync(ContactWriteDto dto, long? exceptContactId)
        {
            var normalizedEmail = NormalizeEmail(dto.Email);
            if (await db.Contacts.AnyAsync(c => c.Email == normalizedEmail && c.Id != exceptContactId))
                return ContactOperationStatus.EmailTaken;

            if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
                return ContactOperationStatus.CategoryNotFound;

            if (dto.CategoryId != BusinessCategoryId && dto.BusinessSubCategoryId is not null)
                return ContactOperationStatus.BusinessSubCategoryNotAllowed;

            if (dto.CategoryId != OtherCategoryId && !string.IsNullOrWhiteSpace(dto.OtherCategory))
                return ContactOperationStatus.OtherCategoryNotAllowed;

            if (dto.BusinessSubCategoryId is int subCategoryId
                && !await db.BusinessSubCategories.AnyAsync(s => s.Id == subCategoryId))
                return ContactOperationStatus.BusinessSubCategoryNotFound;

            if (dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
                return ContactOperationStatus.DateOfBirthInFuture;

            return ContactOperationStatus.Success;
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static void ApplySubCategory(Contact contact, ContactWriteDto dto)
        {
            contact.BusinessSubCategoryId = dto.CategoryId == BusinessCategoryId
                ? dto.BusinessSubCategoryId
                : null;

            contact.OtherCategory = dto.CategoryId == OtherCategoryId
                && !string.IsNullOrWhiteSpace(dto.OtherCategory)
                    ? dto.OtherCategory.Trim()
                    : null;
        }
    }
}
