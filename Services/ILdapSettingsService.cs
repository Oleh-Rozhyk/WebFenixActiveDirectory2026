using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFenixActiveDirectory2026.Models;

namespace WebFenixActiveDirectory2026.Services
{
    public interface ILdapSettingsService
    {
        LdapSettings Get();
        void Save(LdapSettings settings);
    }
}