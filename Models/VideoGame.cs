namespace webApi.Models
{
    public class VideoGame
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string ReleaseDate { get; set; } = string.Empty;
        public string Platform { get; set; }
        
    }
}