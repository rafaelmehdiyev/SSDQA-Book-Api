using ValidationException = BookApi.Exceptions.ValidationException;

namespace BookApi.Endpoints;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");

        // GET /api/books - Public
        group.MapGet("/", async (AppDbContext db) =>
        {
            var books = await db.Books.ToListAsync();
            return Results.Ok(books);
        })
        .WithName("GetAllBooks");

        // GET /api/books/{id} - Public
        group.MapGet("/{id}", async (int id, AppDbContext db) =>
        {
            var book = await db.Books.FindAsync(id);
            if (book is null)
            {
                throw new BookNotFoundException(id);
            }
            return Results.Ok(book);
        })
        .WithName("GetBookById");

        // POST /api/books - Requires Auth
        group.MapPost("/", [Authorize] async (BookDto dto, AppDbContext db) =>
        {
            var validator = new BookValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                throw new ValidationException(errors);
            }

            var book = new Book
            {
                Title = SanitizationService.SanitizeString(dto.Title),
                Author = SanitizationService.SanitizeString(dto.Author),
                Description = SanitizationService.SanitizeString(dto.Description),
                PublishedYear = dto.PublishedYear
            };

            db.Books.Add(book);
            await db.SaveChangesAsync();

            return Results.Created($"/api/books/{book.Id}", book);
        })
        .WithName("CreateBook");

        // PUT /api/books/{id} - Requires Auth
        group.MapPut("/{id}", [Authorize] async (int id, BookDto dto, AppDbContext db) =>
        {
            var validator = new BookValidator();
            var validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage);
                throw new ValidationException(errors);
            }

            var book = await db.Books.FindAsync(id);
            if (book is null)
            {
                throw new BookNotFoundException(id);
            }

            book.Title = SanitizationService.SanitizeString(dto.Title);
            book.Author = SanitizationService.SanitizeString(dto.Author);
            book.Description = SanitizationService.SanitizeString(dto.Description);
            book.PublishedYear = dto.PublishedYear;

            await db.SaveChangesAsync();

            return Results.Ok(book);
        })
        .WithName("UpdateBook");

        // DELETE /api/books/{id} - Requires Auth
        group.MapDelete("/{id}", [Authorize] async (int id, AppDbContext db) =>
        {
            var book = await db.Books.FindAsync(id);
            if (book is null)
            {
                throw new BookNotFoundException(id);
            }

            db.Books.Remove(book);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteBook");
    }
}
