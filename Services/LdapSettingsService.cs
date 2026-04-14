using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using WebFenixActiveDirectory2026.Models;

namespace WebFenixActiveDirectory2026.Services
{
    public class LdapSettingsService : ILdapSettingsService
    {
        private readonly string _path;

        public LdapSettingsService()
        {
            _path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        }

        public LdapSettings Get()
        {
            var json = File.ReadAllText(_path);
            var config = JObject.Parse(json);

            return new LdapSettings
            {
                Host = config["Ldap"]?["Host"]?.ToString(),
                Port = (int?)config["Ldap"]?["Port"] ?? 0,
                BaseDn = config["Ldap"]?["BaseDn"]?.ToString()
            };
        }

        public void Save(LdapSettings settings)
        {
            var json = File.ReadAllText(_path);
            var config = JObject.Parse(json);

            config["Ldap"]["Host"] = settings.Host;
            config["Ldap"]["Port"] = settings.Port;
            config["Ldap"]["BaseDn"] = settings.BaseDn;

            File.WriteAllText(_path, config.ToString());
        }
    }
}