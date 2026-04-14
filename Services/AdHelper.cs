using System;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebFenixActiveDirectory2026.Services
{
    public static class AdHelper
    {

        // =========================
        // STRING
        // =========================
        public static string? GetString(SearchResultEntry entry, string attr)
        {
            if (!entry.Attributes.Contains(attr))
                return null;

            var val = entry.Attributes[attr][0];

            if (val is byte[] bytes)
                return Encoding.UTF8.GetString(bytes);

            return val?.ToString();
        }

        // =========================
        // INT
        // =========================
        public static int? GetInt(SearchResultEntry entry, string attr)
        {
            if (!entry.Attributes.Contains(attr))
                return null;

            return Convert.ToInt32(entry.Attributes[attr][0]);
        }




        public static DateTime? GetDate(SearchResultEntry entry, string attr)
        {
            if (!entry.Attributes.Contains(attr))
                return null;

            var value = entry.Attributes[attr][0];
            if (value == null)
                return null;

            try
            {
                // 1. Вже DateTime (whenCreated)
                if (value is DateTime dt)
                    return dt;

                // 2. FileTime (long)
                if (value is long fileTime)
                {
                    if (fileTime == 0 || fileTime == long.MaxValue)
                        return null;

                    return DateTime.FromFileTimeUtc(fileTime).ToLocalTime();
                }

                // 3. FileTime як byte[] (Linux / LDAP)
                if (value is byte[] bytes && bytes.Length == 8)
                {
                    long ft = BitConverter.ToInt64(bytes, 0);

                    if (ft == 0 || ft == long.MaxValue)
                        return null;

                    return DateTime.FromFileTimeUtc(ft).ToLocalTime();
                }

                // 4. Рядок
                var str = value.ToString();

                if (long.TryParse(str, out long parsedFileTime))
                {
                    if (parsedFileTime == 0 || parsedFileTime == long.MaxValue)
                        return null;

                    return DateTime.FromFileTimeUtc(parsedFileTime).ToLocalTime();
                }

                if (DateTime.TryParse(str, out var parsedDate))
                    return parsedDate;

                return null;
            }
            catch
            {
                return null;
            }
        }


        public static DateTime? WhenCreated(SearchResultEntry entry, string attr)
        {
            if (!entry.Attributes.Contains(attr))
                return null;

            var value = entry.Attributes[attr][0];
            if (value == null)
                return null;

            try
            {
                var str = value.ToString();

                if (string.IsNullOrEmpty(str))
                    return null;

                // Формат LDAP: 20260319102530.0Z
                if (str.Contains("."))
                    str = str.Split('.')[0];

                if (DateTime.TryParseExact(
                        str,
                        "yyyyMMddHHmmss",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.AssumeUniversal,
                        out var dt))
                {
                    return dt.ToLocalTime();
                }

                return null;
            }
            catch
            {
                return null;
            }
        }




        // =========================
        // GROUPS (memberOf)
        // =========================
        public static List<string> GetGroups(SearchResultEntry entry)
        {
            var result = new List<string>();

            if (!entry.Attributes.Contains("memberOf"))
                return result;

            foreach (var g in entry.Attributes["memberOf"])
            {
                string dn;

                if (g is byte[] bytes)
                    dn = Encoding.UTF8.GetString(bytes);
                else
                    dn = g.ToString();

                result.Add(GetGroupName(dn));
            }

            return result;
        }

        // =========================
        // CN з DN
        // =========================
        public static string GetGroupName(string dn)
        {
            if (string.IsNullOrEmpty(dn))
                return "";

            var part = dn.Split(',')[0];
            return part.Replace("CN=", "");
        }

        // =========================
        // SID
        // =========================

        public static string? GetSid(SearchResultEntry entry, string attr)
        {
            if (!entry.Attributes.Contains(attr))
                return null;

            var bytes = entry.Attributes[attr][0] as byte[];
            if (bytes == null)
                return null;

            return ConvertSidToString(bytes);
        }

        private static string ConvertSidToString(byte[] sid)
        {
            var revision = sid[0];
            var subAuthorityCount = sid[1];

            long authority = 0;
            for (int i = 2; i <= 7; i++)
            {
                authority = (authority << 8) | sid[i];
            }

            var result = $"S-{revision}-{authority}";

            int offset = 8;
            for (int i = 0; i < subAuthorityCount; i++)
            {
                uint subAuth = BitConverter.ToUInt32(sid, offset);
                result += "-" + subAuth;
                offset += 4;
            }

            return result;
        }

    }
}