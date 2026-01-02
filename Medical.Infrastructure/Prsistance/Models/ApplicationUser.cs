using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Infrastructure.Prsistance.Models
{
    
    
        public class ApplicationUser : IdentityUser
        {
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string? Gender { get; set; }
            public string? AccessToken { get; set; }
            public string? RefreshToken { get; set; }
            public DateTime? RefreshTokenExpiryTime { get; set; }
            public DateTime? ExpireToken { get; set; }
            public DateTime? RevokeOn { get; set; }
            public DateTime? CreateAt { get; set; } = DateTime.UtcNow;
            public DateTime? UpdateAt { get; set; } 
        }

}

