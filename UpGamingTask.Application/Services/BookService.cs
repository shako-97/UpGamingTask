using UpGamingTask.Application.Dtos.RequestDtos;
using UpGamingTask.Application.Dtos.ResponseDtos;
using UpGamingTask.Application.Interfaces;
using UpGamingTask.Application.Mappers;
using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Application.Services
{
	public class BookService
	{
		private readonly IBookRepo _bookRepo;
		private readonly IAuthorRepo _authorRepo;

		public BookService(IBookRepo bookRepo, IAuthorRepo authorRepo)
		{
			_bookRepo = bookRepo;
			_authorRepo = authorRepo;
		}

		public void Add(BookRequestDto request)
		{
			Author? author = _authorRepo.GetById(request.AuthorId);
			if (author == null)
			{
				throw new Exception("authorId does not exists");
			}

			var newBook = BookMapper.MapRequestToEntity(request);
			_bookRepo.Add(newBook);
		}

		public IEnumerable<BookResponseDto> GetAll()
		{ 
			var books = _bookRepo.GetAll();
			var booksDto = books.Select(x => new BookResponseDto(x, _authorRepo.GetById(x.AuthorId)?.Name));

			return booksDto;
		}

		public IEnumerable<BookResponseDto> GetBooksByAuthorId(int authorId)
		{
			var books = _bookRepo.GetBooksByAuthorId(authorId);
			var booksDto = books.Select(x => new BookResponseDto(x, _authorRepo.GetById(x.AuthorId)?.Name));

			return booksDto;
		}
	}
}
