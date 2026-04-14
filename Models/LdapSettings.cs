using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebFenixActiveDirectory2026.Models
{
    public class LdapSettings
    {
        [Display(Prompt = "111.222.333.444")]
        [Required(ErrorMessage = "Host обов'язковий")]
        [RegularExpression(
        @"^((25[0-5]|2[0-4][0-9]|1\d{2}|[1-9]?\d)\.){3}(25[0-5]|2[0-4][0-9]|1\d{2}|[1-9]?\d)$",
        ErrorMessage = "Невірний формат IP-адреси")]
        public string? Host { get; set; }



        [Display(Prompt = "389")]
        [Required(ErrorMessage = "Port обов'язковий")]
        [Range(1, 65535, ErrorMessage = "Port повинен бути між 1 та 65535")]
        public int? Port { get; set; }



        [Display(Prompt = "OU=Odessa,OU=Network,DC=yasno,DC=com")]
        [Required(ErrorMessage = "Base DN обов'язковий")]
        public string? BaseDn { get; set; }
    }
}