using UpGamingTask.Application.Dtos.ResponseDtos;
using UpGamingTask.Application.Interfaces;
using UpGamingTask.Domain.Interfaces;

namespace UpGamingTask.Application.Services
{
	public class AuthorService : IAuthorService
	{
		private readonly IAuthorRepo _authorRepo;
		private readonly IBookRepo _bookRepo;

		public AuthorService(IAuthorRepo authorRepo, IBookRepo bookRepo)
        {
			_authorRepo = authorRepo;
			_bookRepo = bookRepo;
		}

		public AuthorResponseDto GetById(int id)
		{
			var author = _authorRepo.GetById(id);

			if(author == null)
			{
				throw new KeyNotFoundException($"Author Id : {id} does not exist");
			}

			var bookList = _bookRepo.GetBooksByAuthorId(id);

			return new AuthorResponseDto
			{
				Id = author.ID,
				Name = author.Name,
				Books = bookList?.Select(x => new AuthorBookDto(x.ID, x.Title, x.PublicationYear))
			};
		}
	}
}
