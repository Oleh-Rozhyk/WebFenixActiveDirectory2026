using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.DirectoryServices.Protocols;
using WebFenixActiveDirectory2026.Models;



namespace WebFenixActiveDirectory2026.Services
{
    public class LdapService : ILdapService
    {

        private readonly IConfiguration _config;

        public LdapService(IConfiguration config)
        {
            _config = config;
        }

        public bool Authenticate(string username, string password)
        {
            var host = _config["Ldap:Host"];
            int.TryParse(_config["Ldap:Port"], out int port);

            try
            {
                var identifier = new LdapDirectoryIdentifier(host, port);

                var credential = new NetworkCredential(username, password);

                using var connection = new LdapConnection(identifier, credential);


                // 🔥 ОЦЕ ГОЛОВНЕ
                connection.AuthType = AuthType.Basic;

                // (опціонально, але корисно)
                connection.SessionOptions.ProtocolVersion = 3;


                connection.Bind();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LDAP ERROR: " + ex.ToString());
                return false;
            }
        }

        public List<AdUser> SearchUsers(string filter, string username, string password)
        {
            var host = _config["Ldap:Host"];
            int.TryParse(_config["Ldap:Port"], out int port);
            var baseDn = _config["Ldap:BaseDn"];

            var identifier = new LdapDirectoryIdentifier(host, port);

            var credential = new NetworkCredential(username, password);

            using var connection = new LdapConnection(identifier, credential);

            // 🔥 ОЦЕ ГОЛОВНЕ
            connection.AuthType = AuthType.Basic;

            // (опціонально, але корисно)
            connection.SessionOptions.ProtocolVersion = 3;


            connection.Bind();



            var request = new SearchRequest(
                    baseDn,

                    $"(&(objectCategory=person)(objectClass=user)(|(sAMAccountName=*{filter}*)(displayName=*{filter}*)))",

                    SearchScope.Subtree,
            new[] { "userPrincipalName",
                    "displayName",
                    "mail",
                    "department",
                    "userAccountControl",
                    "company",
                    "description",
                    "memberOf",
                    "manager",
                    "distinguishedName",
                    "extensionAttribute1",
                    "extensionAttribute2",
                    "extensionAttribute3",
                    "homeDirectory",
                    "homeDrive",
                    "title",
                    "lastLogonTimestamp",
                    "whenCreated",
                    "pwdLastSet",
                    "badPwdCount",
                    "lockoutTime",
                    "objectSid",
                    "telephoneNumber",
                    "mobile",
                    "ipPhone",
                    "streetAddress",
                    "l",
                    "st",
                    "postalCode",
                    "co",
                    "c",
                    "logonCount"
                    }
            );

            var response = (SearchResponse)connection.SendRequest(request);

            var users = new List<AdUser>();

            foreach (SearchResultEntry entry in response.Entries)
            {

                var user = new AdUser
                {


                    UserPrincipalName = AdHelper.GetString(entry, "userPrincipalName"),
                    DisplayName = AdHelper.GetString(entry, "displayName"),
                    Email = AdHelper.GetString(entry, "mail"),
                    Department = AdHelper.GetString(entry, "department"),
                    Company = AdHelper.GetString(entry, "company"),
                    Description = AdHelper.GetString(entry, "description"),
                    Title = AdHelper.GetString(entry, "title"),

                    ObjectSid = AdHelper.GetSid(entry, "objectSid"),

                    UserAccountControl = AdHelper.GetInt(entry, "userAccountControl"),

                    Manager = AdHelper.GetString(entry, "manager"),
                    DistinguishedName = AdHelper.GetString(entry, "distinguishedName"),

                    ExtensionAttribute1 = AdHelper.GetString(entry, "extensionAttribute1"),
                    ExtensionAttribute2 = AdHelper.GetString(entry, "extensionAttribute2"),
                    ExtensionAttribute3 = AdHelper.GetString(entry, "extensionAttribute3"),

                    HomeDirectory = AdHelper.GetString(entry, "homeDirectory"),
                    HomeDrive = AdHelper.GetString(entry, "homeDrive"),

                    MemberOf = AdHelper.GetGroups(entry),

                    // Дати
                    LastLogonTimestamp = AdHelper.GetDate(entry, "lastLogonTimestamp"),
                    PwdLastSet = AdHelper.GetDate(entry, "pwdLastSet"),
                    LockoutTime = AdHelper.GetDate(entry, "lockoutTime"),

                    WhenCreated = AdHelper.WhenCreated(entry, "whenCreated"),


                    // Числа
                    BadPwdCount = AdHelper.GetInt(entry, "badPwdCount"),

                    // телефони
                    Phone = AdHelper.GetString(entry, "telephoneNumber"),
                    Mobile = AdHelper.GetString(entry, "mobile"),
                    IpPhone = AdHelper.GetString(entry, "ipPhone"),

                    // адреса
                    Street = AdHelper.GetString(entry, "streetAddress"),
                    City = AdHelper.GetString(entry, "l"),
                    Sstate = AdHelper.GetString(entry, "st"),
                    PostalCode = AdHelper.GetString(entry, "postalCode"),
                    Country = AdHelper.GetString(entry, "co"),
                    CountryCode = AdHelper.GetString(entry, "c"),

                    LogonCount = AdHelper.GetInt(entry, "logonCount")
                };

                users.Add(user);
            }

            return users;
        }

        public List<AdComputer> SearchComputers(string filter, string username, string password)
        {
            var host = _config["Ldap:Host"];
            int.TryParse(_config["Ldap:Port"], out int port);
            var baseDn = _config["Ldap:BaseDn"];

            var identifier = new LdapDirectoryIdentifier(host, port);

            // це коли ми пкередаэмо через сесию в метод
            var credential = new NetworkCredential(username, password);

            using var connection = new LdapConnection(identifier, credential);

            // 🔥 ОЦЕ ГОЛОВНЕ
            connection.AuthType = AuthType.Basic;

            // (опціонально, але корисно)
            connection.SessionOptions.ProtocolVersion = 3;


            connection.Bind();



            var request = new SearchRequest(
                baseDn,

                $"(&(objectClass=computer)(|(name=*{filter}*)(dNSHostName=*{filter}*)(description=*{filter}*)))",

                SearchScope.Subtree,
                new[] { "name",
                        "objectSid",
                        "dNSHostName",
                        "managedBy",
                                "distinguishedName",
                        "description",
                        "operatingSystem",
                        "operatingSystemVersion",
                        "whenCreated",
                        "lastLogon",
                        "memberOf",
                        "logonCount",

                }
            );

            var response = (SearchResponse)connection.SendRequest(request);

            var computers = new List<AdComputer>();

            foreach (SearchResultEntry entry in response.Entries)
            {

                var computer = new AdComputer
                {

                    Name = AdHelper.GetString(entry, "name"),
                    DNSHostName = AdHelper.GetString(entry, "dNSHostName"),
                    ManagedBy = AdHelper.GetString(entry, "managedBy"),

                    ObjectSid = AdHelper.GetSid(entry, "objectSid"),

                    DistinguishedName = AdHelper.GetString(entry, "distinguishedName"),

                    Description = AdHelper.GetString(entry, "description"),

                    OperatingSystem = AdHelper.GetString(entry, "operatingSystem"),
                    OperatingSystemVersion = AdHelper.GetString(entry, "operatingSystemVersion"),
                    WhenCreated = AdHelper.WhenCreated(entry, "whenCreated"),
                    LastLogon = AdHelper.GetDate(entry, "lastLogon"),

                    MemberOf = AdHelper.GetGroups(entry),
                    LogonCount = AdHelper.GetInt(entry, "logonCount")

                };
                computers.Add(computer);

            }

            return computers;
        }

    }
}