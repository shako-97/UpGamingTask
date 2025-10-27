using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Application.Interfaces
{
	public interface IAuthorRepo
	{
		public Author? GetById(int id);
	}
}
