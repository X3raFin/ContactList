using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ContactListBackend.Dtos;
using ContactListBackend.Services;

namespace ContactListBackend.Controllers
{
    // [ApiController] waliduje DTO przed metodą (błąd = 400), ControllerBase daje Ok(), NoContent() itd.
    // Kontroler tylko przekazuje dane do serwisu; błędy obsługuje GlobalExceptionHandler.
    [ApiController]
    [Route("api/contacts")]
    public class ContactsController(IContactService contactService) : ControllerBase
    {
        // Pobieramy wszystkie kontakty. W tej metodzie jako typ zwracany jest paginacja
        // przez wzgląd na chęć utrzymania porządku przy powiększaniu się bazy danych.
        // Zapewnia skalowalność i zwiększa wydajność Api.
        // [FromQuery] jest potrzebne, bo klasę DTO framework domyślnie szukałby w body.
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<ContactListItemDto>>> GetAll([FromQuery] PaginationQueryDto query) =>
            Ok(await contactService.GetPageAsync(query));

        // Pobieramy wszystkie informacje o wybranym kontakcie. Sprawdzamy czy wartość
        // podana w url pasuje do typu long, jeżeli nie program nie dojdzie nawet do
        // endpointu, rzuci 404.
        [HttpGet("{id:long}")]
        public async Task<ActionResult<ContactDetailsDto>> GetById(long id) =>
            Ok(await contactService.GetByIdAsync(id));

        // Tworzymy nowy kontakt. [Authorize] wymaga ważnego tokenu JWT - bez niego 401.
        // Zwracamy 201; przy wyjątku z serwisu odpowiedź przygotowuje GlobalExceptionHandler.
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ContactDetailsDto>> Create(CreateContactDto dto) =>
            StatusCode(StatusCodes.Status201Created, await contactService.CreateAsync(dto));

        // Aktualizujemy wybrany kontakt.
        [Authorize]
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, UpdateContactDto dto)
        {
            await contactService.UpdateAsync(id, dto);
            return NoContent();
        }

        // Usuwamy wybrany kontakt.
        [Authorize]
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            await contactService.DeleteAsync(id);
            return NoContent();
        }
    }
}
