using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Domain.Interfaces
{
	public interface IAuthorRepo
	{
		public Author? GetById(int id);
	}
}
