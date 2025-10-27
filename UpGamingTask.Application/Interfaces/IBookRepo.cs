using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Application.Interfaces
{
	public interface IBookRepo
	{
		IEnumerable<Book> GetAll();
		Book Add(Book book);
		public IEnumerable<Book> GetBooksByAuthorId(int authorId);
	}
}
