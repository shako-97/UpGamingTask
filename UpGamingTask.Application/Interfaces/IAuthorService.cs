using UpGamingTask.Application.Dtos.ResponseDtos;

namespace UpGamingTask.Application.Interfaces
{
	public interface IAuthorService
	{
		AuthorResponseDto GetById(int id);
	}
}
