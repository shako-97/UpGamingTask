using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using UpGamingTask.Application.Dtos.RequestDtos;
using UpGamingTask.Application.Interfaces;
using UpGamingTask.Application.Services;
using UpGamingTask.Application.Validators;
using UpGamingTask.Domain.Interfaces;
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
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/books", ([FromQuery] int? publicationYear, [FromQuery] string SortBy, IBookService service) =>
{
	var books = service.GetAll(publicationYear, SortBy);
	return Results.Ok(books);
});

app.MapGet("/api/authors/{authorId}/books", ([FromRoute] int authorId, IBookService service) =>
{
	var books = service.GetBooksByAuthorId(authorId);
	return books.Any()
		? Results.Ok(books)
		: Results.NotFound($"No books found for author ID {authorId}");
});

app.MapPost("/api/books", async (BookRequestDto request, IBookService service, IValidator<BookRequestDto> validator) =>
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

app.MapPut("/api/books/{Id}", async ([FromRoute] int Id, [FromBody] BookRequestDto request, IBookService service, IValidator<BookRequestDto> validator) =>
{
	var validationResult = await validator.ValidateAsync(request);
	if (!validationResult.IsValid)
	{
		return Results.BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
	}

	try
	{
		service.Update(Id, request);
		return Results.Ok();
	}
	catch (Exception ex)
	{
		switch (ex)
		{
			case KeyNotFoundException:
				return Results.NotFound(ex.Message);
			case InvalidOperationException:
				return Results.BadRequest(ex.Message);
			default:
				return Results.Problem();
		}
	}
});

app.MapGet("/api/Authors/{Id}", ([FromRoute] int Id, IAuthorService service) =>
{
	try
	{
		var author = service.GetById(Id);
		return Results.Ok(author);
	}
	catch (Exception ex)
	{
		switch (ex)
		{
			case KeyNotFoundException:
				return Results.NotFound(ex.Message);
			default:
				return Results.BadRequest(ex.Message);
		}
	}
});
app.UseAuthorization();

app.MapControllers();

app.Run();
