using FluentValidation;
using UpGamingTask.Application.Dtos.RequestDtos;
using UpGamingTask.Application.Interfaces;
using UpGamingTask.Application.Services;
using UpGamingTask.Application.Validators;
using UpGamingTask.Infrastructure.Repositories;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddValidatorsFromAssemblyContaining<BookValidator>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBookRepo, BookRepo>();
builder.Services.AddScoped<IAuthorRepo, AuthorRepo>();
builder.Services.AddScoped<BookService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/books", ( BookService service) =>
{
	var books = service.GetAll();
	return Results.Ok(books);
});

app.MapGet("/api/authors/{id}/books", (int authorId, BookService service) =>
{
	var books = service.GetBooksByAuthorId(authorId);
	return books.Any()
		? Results.Ok(books)
		: Results.NotFound($"No books found for author ID {authorId}");
});

app.MapPost("/api/books", async (BookRequestDto request, BookService service, IValidator<BookRequestDto> validator) =>
{
	var validationResult = await validator.ValidateAsync(request);
	if (!validationResult.IsValid)
	{
		return Results.BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
	}

	try
	{
		service.Add(request);
		return Results.StatusCode(201);
	}
	catch (Exception ex)
	{
		return Results.BadRequest(new { error = ex.Message });
	}
});
app.UseAuthorization();

app.MapControllers();

app.Run();
