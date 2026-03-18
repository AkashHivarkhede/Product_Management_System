using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    [Table("Category")]
    public  class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter category name")]  

        public string Name { get; set; }

        public string? ImagePath { get; set; } // save image path in database

        [NotMapped] // this property will not be mapped to database
        public IFormFile? ImageFile { get; set; } // userd only for uploading image

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
