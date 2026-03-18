using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    [Table("Product")]
    public  class Product
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Please Enter product name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please enter price")]
        public decimal Price { get; set; }

        public string? ImagePath { get; set; } // save image path in database

        [NotMapped] // this property will not be mapped to database
        public IFormFile? ImageFile { get; set; } // used only for uploading image

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        
        public Category? Category { get; set; }
    }
}
