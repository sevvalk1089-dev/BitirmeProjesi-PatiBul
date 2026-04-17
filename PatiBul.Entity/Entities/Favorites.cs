namespace PatiBul.Entity.Entities
{
    public class Favorite
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int DogId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}