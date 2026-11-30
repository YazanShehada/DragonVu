using DragonVu.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DragonVu.Domain.Entities
{
    public class Chapter
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [ValidateNever]
        public Subject? Subject { get; set; }

        [Required]
        public string Name { get; set; }
        
        [Required]
        public int Number { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ValidateNever]
        public ICollection<Question>? Questions { get; set; } = new List<Question>();


    }
}
