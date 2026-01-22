namespace GameFinalApp.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Game>? Games { get; set; }
    }
}
