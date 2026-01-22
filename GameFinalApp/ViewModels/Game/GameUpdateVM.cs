using System.ComponentModel.DataAnnotations;

namespace GameFinalApp.ViewModels.Game
{
    public class GameUpdateVM
    {       
        public int Id { get; set; }
        public string Name { get; set; }     
        public IFormFile? Image { get; set; }      
        public decimal Price { get; set; }    
        public int CategoryId { get; set; }
    }
}
