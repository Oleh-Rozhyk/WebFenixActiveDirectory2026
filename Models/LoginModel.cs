using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebFenixActiveDirectory2026.Models
{
    public class LoginModel
    {
        
    [Required]
    public required string Username { get; set; }

    [Required]
    public required string Password { get; set; }

    }
}