using UpGamingTask.Domain.Entities;
using UpGamingTask.Domain.Interfaces;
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

		public IEnumerable<Book> GetAll(int? year, string sortBy)
		{
			var result = _books;
			if (year.HasValue)
			{
				result = result.Where(x => x.PublicationYear == year.Value).ToList();
			}

			if (string.IsNullOrEmpty(sortBy))
			{
				result.OrderBy(x => x.Title == sortBy);
			}

			return result;
		}
		public IEnumerable<Book>? GetBooksByAuthorId(int authorId)
		{
			return _books.Where(x => x.AuthorId == authorId);
		}

		public void Update(Book book)
		{
			var entity = _books.First(x => x.ID == book.ID);
			entity.AuthorId = book.AuthorId;
			entity.Title = book.Title;
			entity.PublicationYear = book.PublicationYear;
		}

		public Book? GetById(int Id)
		{
			return _books.FirstOrDefault(x => x.ID == Id);
		}
		private int GenerateId()
		{
			return _books.Count + 1;
		}
	}
}
