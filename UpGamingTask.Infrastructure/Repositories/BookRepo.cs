using UpGamingTask.Application.Interfaces;
using UpGamingTask.Domain.Entities;
using UpGamingTask.Infrastructure.Data;

namespace UpGamingTask.Infrastructure.Repositories
{
	public class BookRepo : IBookRepo
	{
		private readonly List<Book> _books = InMemoryData._books;
		private readonly IAuthorRepo _authorRepo;

		public BookRepo(IAuthorRepo authorRepo)
		{
			_authorRepo = authorRepo;
		}

		public Book Add(Book book)
		{
			book.ID = GenerateId();
			_books.Add(book);
			return book;
		}

		public IEnumerable<Book> GetAll()
		{
			return _books;
		}

		public IEnumerable<Book> GetBooksByAuthorId(int authorId)
		{
			return  _books.Where(x => x.AuthorId == authorId);
			
		}

		private int GenerateId()
		{
			return _books.Count + 1;
		}
	}
}
