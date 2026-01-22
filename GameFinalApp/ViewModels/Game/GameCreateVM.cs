using System.ComponentModel.DataAnnotations;

namespace GameFinalApp.ViewModels.Game
{
    public class GameCreateVM
    {
        [Required,MaxLength(256)]
        public string Name { get; set; }
        [Required]
        public IFormFile Image { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
