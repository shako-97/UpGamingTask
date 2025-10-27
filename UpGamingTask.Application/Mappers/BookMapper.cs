using UpGamingTask.Application.Dtos.RequestDtos;
using UpGamingTask.Application.Dtos.ResponseDtos;
using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Application.Mappers
{
	public static class BookMapper
	{
		public static Book MapRequestToEntity(BookRequestDto request)
		{
			return new Book(0, request.Title, request.AuthorId, request.PublicationYear);
		}

		public static BookResponseDto MapEntityToResponse(Book book, string authorName)
		{
			return new BookResponseDto(book, authorName);
		}
	}
}
