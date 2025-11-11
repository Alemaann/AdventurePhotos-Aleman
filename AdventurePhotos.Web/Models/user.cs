namespace AdventurePhotos.Web.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "user";
        public DateTime DateCreated { get; set; } = DateTime.Now;

        // Relaciones
        public ICollection<Photo>? Photos { get; set; }
        public ICollection<Comment>? Comments { get; set; }
    }
}
