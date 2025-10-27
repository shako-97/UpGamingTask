namespace UpGamingTask.Domain.Entities
{
	public class Book
	{
		public int ID { get;  set; }
		public string Title { get;  set; }
		public int AuthorId { get;  set; }
		public int PublicationYear { get;  set; }

		public Book(int id, string title, int authorId, int publicationYear)
		{
			ID = id;
			Title = title;
			AuthorId = authorId;
			PublicationYear = publicationYear;
		}
		public void ChangeDetails(string title, int authorId, int publicationYear)
		{
			Title = title;
			AuthorId = authorId;
			PublicationYear = publicationYear;
		}
	}
}
