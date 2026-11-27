using ContactListBackend.Enums;
using Microsoft.AspNetCore.Mvc;
using ContactListBackend.Dtos;
using ContactListBackend.Services;

namespace ContactListBackend.Controllers
{
    [ApiController]
    [Route("api/contacts")]
    public class ContactsController(IContactService contactService) : ControllerBase
    {
        // Pobieramy wszystkie kontakty. W tej metodzie jako typ zwracany jest paginacja
        // przez wzgląd na chęć utrzymania porządku przy powiększaniu się bazy danych.
        // Zapewnia skalowalność i zwiększa wydajność Api.
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<ContactListItemDto>>> GetAll([FromQuery] PaginationQueryDto query) =>
            Ok(await contactService.GetPageAsync(query));

        // Pobieramy wszystkie informacje o wybranym kontakcie. Sprawdzamy czy wartość
        // podana w url pasuje do typu long, jeżeli nie program nie dojdzie nawet do
        // endpointu, rzuci 404.
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ContactDetailsDto>> GetById(long id)
        {
            var contact = await contactService.GetByIdAsync(id);
            return contact is null ? Problem(title: $"Nie znaleziono kontaktu o podanym id {id}", statusCode: StatusCodes.Status404NotFound) : Ok(contact);
        }

        // Tworzymy nowy kontakt.
        [HttpPost]
        public async Task<ActionResult<ContactDetailsDto>> Create(CreateContactDto dto)
        {
            var result = await contactService.CreateAsync(dto);
            if (result.Status != ContactOperationStatus.Success)
                return ToErrorResult(result.Status);

            return CreatedAtAction(nameof(GetById), new { id = result.Contact!.Id }, result.Contact);
        }

        // Aktualizujemy wybrany kontakt.
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, UpdateContactDto dto)
        {
            var status = await contactService.UpdateAsync(id, dto);
            return status == ContactOperationStatus.Success ? NoContent() : ToErrorResult(status);
        }

        // Usuwamy wybrany kontakt.
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id) =>
            await contactService.DeleteAsync(id) ? NoContent() : NotFound();

        private ActionResult ToErrorResult(ContactOperationStatus status)
        {
            return status switch
            {
                ContactOperationStatus.NotFound => NotFound(),
                ContactOperationStatus.EmailTaken => Problem(
                    title: "Email jest już zajęty.",
                    statusCode: StatusCodes.Status409Conflict),
                ContactOperationStatus.CategoryNotFound => Problem(
                    title: "Wybrana kategoria nie istnieje.",
                    statusCode: StatusCodes.Status400BadRequest),
                ContactOperationStatus.BusinessSubCategoryNotFound => Problem(
                    title: "Wybrana podkategoria nie istnieje.",
                    statusCode: StatusCodes.Status400BadRequest),
                ContactOperationStatus.BusinessSubCategoryNotAllowed => Problem(
                    title: "Podkategorię ze słownika można wybrać tylko dla kategorii służbowej.",
                    statusCode: StatusCodes.Status400BadRequest),
                ContactOperationStatus.OtherCategoryNotAllowed => Problem(
                    title: "Własną podkategorię można wpisać tylko dla kategorii „inny”.",
                    statusCode: StatusCodes.Status400BadRequest),
                ContactOperationStatus.DateOfBirthInFuture => Problem(
                    title: "Data urodzenia nie może być z przyszłości.",
                    statusCode: StatusCodes.Status400BadRequest),
                _ => Problem(statusCode: StatusCodes.Status500InternalServerError)
            };
        }
    }
}
