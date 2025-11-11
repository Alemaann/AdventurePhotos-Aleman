namespace AdventurePhotos.Web.Models
{
    public class Photo
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public int OwnerId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relaciones
        public User? Owner { get; set; }
        public ICollection<Comment>? Comments { get; set; }
    }
}
