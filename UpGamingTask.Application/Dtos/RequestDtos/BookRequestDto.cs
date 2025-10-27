using UpGamingTask.Domain.Entities;

namespace UpGamingTask.Application.Dtos.RequestDtos
{
	public class BookRequestDto
	{
		public string Title { get; set; } = string.Empty;
		public int AuthorId { get; set; }
		public int PublicationYear { get; set; }
	}
}
