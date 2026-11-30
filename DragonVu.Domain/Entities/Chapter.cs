using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DragonVu.Models
{
    public class Chapter
    {
        [Key]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يرجى اختيار المادة")]
        public int SubjectId { get; set; }

        [ValidateNever]
        public Subject? Subject { get; set; }

        [Required(ErrorMessage = "اسم الفصل مطلوب")]
        public string Name { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "ترتيب الفصل يجب أن يكون أكبر من صفر")]
        public int Number { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ValidateNever]
        public ICollection<Question>? Questions { get; set; } = new List<Question>();


    }
}
