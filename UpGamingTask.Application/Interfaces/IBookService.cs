using UpGamingTask.Application.Dtos.RequestDtos;
using UpGamingTask.Application.Dtos.ResponseDtos;

namespace UpGamingTask.Application.Interfaces
{
	public interface IBookService
	{
		void Add(BookRequestDto request);
		IEnumerable<BookResponseDto> GetAll(int? publicationYear, string sortBy);
		IEnumerable<BookResponseDto> GetBooksByAuthorId(int authorId);
		void Update(int Id, BookRequestDto request);
	}
}
