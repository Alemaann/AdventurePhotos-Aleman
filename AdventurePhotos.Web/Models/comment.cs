namespace AdventurePhotos.Web.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int PhotoId { get; set; }
        public int AuthorId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relaciones
        public Photo? Photo { get; set; }
        public User? Author { get; set; }
    }
}
