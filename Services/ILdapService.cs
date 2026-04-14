using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFenixActiveDirectory2026.Models;
using System.Collections.Generic;

namespace WebFenixActiveDirectory2026.Services
{
    public interface ILdapService
    {
        bool Authenticate(string username, string password);

        List<AdUser> SearchUsers(string filter, string username, string password);

        List<AdComputer> SearchComputers(string filter, string username, string password); // простий список комп’ютерів
    }
}