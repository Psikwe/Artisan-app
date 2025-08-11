namespace ArtisanConnect.API.Models
{
    public class Artisan
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Profession { get; set; } = "";
        public bool IsAvailable { get; set; } = true;
        public decimal Earnings { get; set; } = 0;
    }
}
