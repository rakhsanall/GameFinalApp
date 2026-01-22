using System.ComponentModel.DataAnnotations;

namespace GameFinalApp.ViewModels.Category
{
    public class CategoryCreateVM
    {
        [Required, MaxLength(256)]
        public string Name { get; set; }
    }
}
