using FluentValidation;
using UpGamingTask.Application.Dtos.RequestDtos;

namespace UpGamingTask.Application.Validators
{
	public class BookValidator : AbstractValidator<BookRequestDto>
	{
		public BookValidator()
		{
			RuleFor(x => x.Title)
				.NotEmpty()
				.NotNull()
				.WithMessage("Title is required.");

			RuleFor(x => x.AuthorId)
				.GreaterThan(0)
				.WithMessage("AuthorId must be greater than zero.");

			RuleFor(x => x.PublicationYear)
				.InclusiveBetween(1900, DateTime.Now.Year)
				.WithMessage("Publication year must be valid.");
		}
	}
}
