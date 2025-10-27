namespace UpGamingTask.Application.Dtos.ResponseDtos
{
	public class AuthorResponseDto
	{
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public IEnumerable<AuthorBookDto>? Books { get; set; } 
    }

    public class AuthorBookDto
    {
        public AuthorBookDto(int Id, string title, int publicationYear)
        {
            ID = Id;
            Title = title;
            PublicationYear = publicationYear;
		}

        public int ID { get; set; }
		public string Title { get; set; } = string.Empty;
		public int PublicationYear { get; set; }
	}
}
