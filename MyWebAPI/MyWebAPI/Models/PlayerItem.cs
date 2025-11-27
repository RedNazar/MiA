using System.ComponentModel.DataAnnotations;

namespace MyWebAPI.Models
{
    public class PlayerItem
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Поле 'Name' є обов'язковим.")]
        [MinLength(3, ErrorMessage = "Назва має містити щонайменше 3 символи.")]
        [MaxLength(100, ErrorMessage = "Назва не може перевищувати 100 символів.")]
        public string Name { get; set; }
    }
}