using UpGamingTask.Application.Interfaces;
using UpGamingTask.Domain.Entities;
using UpGamingTask.Infrastructure.Data;

namespace UpGamingTask.Infrastructure.Repositories
{
	public class AuthorRepo : IAuthorRepo
	{
		private readonly List<Author> _authors = InMemoryData._authors;
		public Author? GetById(int id)
		{
			return _authors.FirstOrDefault(x => x.ID == id); 
		}
	}
}
