namespace UpGamingTask.Domain.Entities
{
	public class Author
	{
		public int ID { get;  set; }
		public string Name { get;  set; }

		public Author(int id, string name)
		{

			ID = id;
			Name = name;
		}
	}
}
