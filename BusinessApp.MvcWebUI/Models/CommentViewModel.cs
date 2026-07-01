using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessApp.CarpetWash.MvcWebUI.Models
{
    public class CommentViewModel
    {
        public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Geçersiz içerik.")]
        public int ContentId { get; set; }
        public int ParentId { get; set; }
        public string UserId { get; set; }

        [Required(ErrorMessage = "Adınızı yazınız.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "Ad alanı 2-64 karakter arasında olmalıdır.")]
        [RegularExpression(@"^[\p{L}\p{M}\s'.-]+$", ErrorMessage = "Ad alanında geçersiz karakter var.")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "E-posta adresinizi yazınız.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yazınız.")]
        [StringLength(128, ErrorMessage = "E-posta adresi en fazla 128 karakter olabilir.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Yorumunuzu yazınız.")]
        [StringLength(512, MinimumLength = 3, ErrorMessage = "Yorum 3-512 karakter arasında olmalıdır.")]
        public string Text { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string Website { get; set; }
    }
}
