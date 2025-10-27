using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Infrastructure.Data
{
	public static class InMemoryData
	{
		public static List<Author> _authors = new List<Author>
		{
			new Author(1, "Robert C. Martin"),
			new Author(2, "Jeffrey Richter")
		};

		public static List<Book> _books = new List<Book>
		{
			new Book(1, "Clean Code", 1, 2008),
			new Book(2, "CLR via C#", 2, 2012),
			new Book(3, "The Clean Coder", 1, 2011)
		};
	}
}
