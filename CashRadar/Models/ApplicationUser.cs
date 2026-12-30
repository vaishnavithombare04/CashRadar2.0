using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CashRadar.Models
{
    /// <summary>
    /// Application user extending ASP.NET Core IdentityUser with CashRadar profile and status fields.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}

