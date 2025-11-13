using System.ComponentModel.DataAnnotations;

namespace FreeStyler.Components.Models
{
    public class Style
    {
        public int Id { get;set; }
        [Required]
        public  string Name { get; set; }
        public string Colour { get; set; }
        public decimal RSP { get; set; }
        public decimal Cost_Price { get; set; }
        public string Image_Url { get; set; }

    }
}
