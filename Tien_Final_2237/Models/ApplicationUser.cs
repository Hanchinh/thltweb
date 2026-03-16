using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Tien_Final_2237.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        public string? FirstName { get; set; }
        [StringLength(100)]
        public string? LastName { get; set; }
        [StringLength(300)]
        public string? Address { get; set; }
        public int? Age { get; set; }
    }
}
