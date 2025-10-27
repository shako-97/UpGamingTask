using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Application.Dtos.ResponseDtos
{
	public class BookResponseDto
	{
		public int ID { get; set; }
		public string Title { get; set; } = string.Empty;
		public int AuthorId { get; set; }
		public int PublicationYear { get; set; }
		public string AuthorName { get; set; } = string.Empty;

        public BookResponseDto(Book book, string? authorName)
        {
			ID = book.ID;
			Title = book.Title;
			AuthorId = book.AuthorId;
			PublicationYear = book.PublicationYear;
			AuthorName = authorName;
        }
    }
}
