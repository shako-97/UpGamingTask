using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Domain.Interfaces
{
	public interface IBookRepo
	{
		IEnumerable<Book> GetAll(int? publicationYear, string sortBy);
		Book Add(Book book);
		IEnumerable<Book>? GetBooksByAuthorId(int authorId);
		void Update(Book book);
		Book? GetById(int Id);
	}
}
