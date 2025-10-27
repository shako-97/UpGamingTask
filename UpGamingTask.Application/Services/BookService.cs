using Microsoft.AspNetCore.Components.Web;
using UpGamingTask.Application.Dtos.RequestDtos;
using UpGamingTask.Application.Dtos.ResponseDtos;
using UpGamingTask.Application.Interfaces;
using UpGamingTask.Application.Mappers;
using UpGamingTask.Domain.Entities;
using UpGamingTask.Domain.Interfaces;

namespace UpGamingTask.Application.Services
{
	public class BookService : IBookService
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
				throw new KeyNotFoundException($"authorId : {request.AuthorId} does not exists");
			}

			var newBook = BookMapper.MapRequestToEntity(request);
			_bookRepo.Add(newBook);
		}

		public IEnumerable<BookResponseDto> GetAll(int? publicationYear, string sortBy)
		{
			var books = _bookRepo.GetAll(publicationYear, sortBy);
			var booksDto = books.Select(x => new BookResponseDto(x, _authorRepo.GetById(x.AuthorId)?.Name));

			return booksDto;
		}

		public IEnumerable<BookResponseDto>? GetBooksByAuthorId(int authorId)
		{
			var books = _bookRepo.GetBooksByAuthorId(authorId);
			var booksDto = books?.Select(x => new BookResponseDto(x, _authorRepo.GetById(x.AuthorId)?.Name));

			return booksDto;
		}
		public void Update(int Id, BookRequestDto request)
		{
			if (_authorRepo.GetById(request.AuthorId) == null)
			{
				throw new InvalidOperationException($"authorId : {request.AuthorId} does not exists");
  			}

			var book = _bookRepo.GetById(Id);

			if (book == null)
			{
				throw new KeyNotFoundException($"Book Id:{Id} does not exists");
			}

			book.ChangeDetails(request.Title, request.AuthorId, request.PublicationYear);
			_bookRepo.Update(book);
		}
	}
}
