using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DragonVu.Models
{
    public class College
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }



        [ValidateNever]
        public ICollection<ApplicationUser> Users { get; set; }
            = new List<ApplicationUser>();

    }
}