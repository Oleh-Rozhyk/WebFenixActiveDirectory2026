using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;

namespace WebFenixActiveDirectory2026.Models
{
    public class AdUser
    {


        public string? UserPrincipalName { get; set; }

        public string? DisplayName { get; set; }

        public string? Email { get; set; }


        // професія + відділ
        public IEnumerable<string?> PositionList => new[] { Title, Department, Company }
        .Where(x => !string.IsNullOrWhiteSpace(x));

        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Company { get; set; }




        [Flags]
        public enum UacFlags
        {
            SCRIPT = 0x0001,
            ACCOUNTDISABLE = 0x0002,
            HOMEDIR_REQUIRED = 0x0008,
            LOCKOUT = 0x0010,
            PASSWD_NOTREQD = 0x0020,
            PASSWD_CANT_CHANGE = 0x0040,
            ENCRYPTED_TEXT_PASSWORD_ALLOWED = 0x0080,
            TEMP_DUPLICATE_ACCOUNT = 0x0100,
            NORMAL_ACCOUNT = 0x0200,
            INTERDOMAIN_TRUST_ACCOUNT = 0x0800,
            WORKSTATION_TRUST_ACCOUNT = 0x1000,
            SERVER_TRUST_ACCOUNT = 0x2000,
            DONT_EXPIRE_PASSWORD = 0x10000,
            MNS_LOGON_ACCOUNT = 0x20000,
            SMARTCARD_REQUIRED = 0x40000,
            TRUSTED_FOR_DELEGATION = 0x80000,
            NOT_DELEGATED = 0x100000,
            USE_DES_KEY_ONLY = 0x200000,
            DONT_REQUIRE_PREAUTH = 0x400000,
            PASSWORD_EXPIRED = 0x800000,
            TRUSTED_TO_AUTH_FOR_DELEGATION = 0x1000000
        }
        public int? UserAccountControl { get; set; }

        public UacFlags Uac => (UacFlags)(UserAccountControl ?? 0);


        public bool IsScript => Uac.HasFlag(UacFlags.SCRIPT);

        public bool IsDisabled => Uac.HasFlag(UacFlags.ACCOUNTDISABLE);

        public bool HomeDirRequired => Uac.HasFlag(UacFlags.HOMEDIR_REQUIRED);

        public bool IsLocked => Uac.HasFlag(UacFlags.LOCKOUT);

        public bool PasswordNotRequired => Uac.HasFlag(UacFlags.PASSWD_NOTREQD);

        public bool PasswordCantChange => Uac.HasFlag(UacFlags.PASSWD_CANT_CHANGE);

        public bool EncryptedPasswordAllowed => Uac.HasFlag(UacFlags.ENCRYPTED_TEXT_PASSWORD_ALLOWED);

        public bool IsTempAccount => Uac.HasFlag(UacFlags.TEMP_DUPLICATE_ACCOUNT);

        public bool IsNormalAccount => Uac.HasFlag(UacFlags.NORMAL_ACCOUNT);

        public bool IsInterdomain => Uac.HasFlag(UacFlags.INTERDOMAIN_TRUST_ACCOUNT);

        public bool IsComputer => Uac.HasFlag(UacFlags.WORKSTATION_TRUST_ACCOUNT);

        public bool IsDC => Uac.HasFlag(UacFlags.SERVER_TRUST_ACCOUNT);

        public bool PasswordNeverExpires => Uac.HasFlag(UacFlags.DONT_EXPIRE_PASSWORD);

        public bool IsMnsAccount => Uac.HasFlag(UacFlags.MNS_LOGON_ACCOUNT);

        public bool SmartcardRequired => Uac.HasFlag(UacFlags.SMARTCARD_REQUIRED);

        public bool TrustedForDelegation => Uac.HasFlag(UacFlags.TRUSTED_FOR_DELEGATION);

        public bool NotDelegated => Uac.HasFlag(UacFlags.NOT_DELEGATED);

        public bool UseDesKeyOnly => Uac.HasFlag(UacFlags.USE_DES_KEY_ONLY);

        public bool DontRequirePreauth => Uac.HasFlag(UacFlags.DONT_REQUIRE_PREAUTH);

        public bool PasswordExpired => Uac.HasFlag(UacFlags.PASSWORD_EXPIRED);

        public bool TrustedToAuth => Uac.HasFlag(UacFlags.TRUSTED_TO_AUTH_FOR_DELEGATION);


        public IEnumerable<string> UacDescriptions
        {
            get
            {
                // 🔹 Статус
                if (IsDisabled) yield return "🚫 Вимкнений";
                else yield return "🟢 Активний";

                // 🔹 Тип об'єкта
                if (IsDC) yield return "🖥 Контролер домену";
                else if (IsComputer) yield return "💻 Комп’ютер";
                else if (IsNormalAccount) yield return "👤 Користувач";

                // 🔹 Паролі
                if (PasswordNeverExpires) yield return "🔑 Пароль не закінчується";
                if (PasswordNotRequired) yield return "⚠️ Пароль не потрібен";
                if (PasswordCantChange) yield return "🔒 Не можна змінити пароль";
                if (PasswordExpired) yield return "⏰ Пароль прострочений";

                // 🔹 Безпека
                if (IsLocked) yield return "🔒 Заблокований";
                if (SmartcardRequired) yield return "💳 Смарт-карта";
                if (DontRequirePreauth) yield return "⚠️ Без pre-auth";

                // 🔹 Делегація
                if (TrustedForDelegation) yield return "🔁 Делегація дозволена";
                if (NotDelegated) yield return "⛔ Делегація заборонена";
                if (TrustedToAuth) yield return "🔐 Trusted to auth";

                // 🔹 Інше
                if (HomeDirRequired) yield return "📁 Потрібна домашня папка";
                if (EncryptedPasswordAllowed) yield return "🔐 Зашифрований пароль";
                if (UseDesKeyOnly) yield return "⚠️ Тільки DES";
                if (IsTempAccount) yield return "🧪 Тимчасовий акаунт";
                if (IsInterdomain) yield return "🌐 Міждоменний акаунт";
                if (IsMnsAccount) yield return "🧩 MNS акаунт";
                if (IsScript) yield return "📜 Script";
            }
        }










        public string? Description { get; set; }
        public List<string>? MemberOf { get; set; }
        public string? Manager { get; set; }
        public string? DistinguishedName { get; set; }






        public IEnumerable<string?> ExtensionAttributesList =>
            new[] { ExtensionAttribute1, ExtensionAttribute2, ExtensionAttribute3 }
         .Where(x => !string.IsNullOrWhiteSpace(x));

        public string ExtensionAttributes =>
            string.Join(" | ", ExtensionAttributesList);
        public string? ExtensionAttribute1 { get; set; }
        public string? ExtensionAttribute2 { get; set; }
        public string? ExtensionAttribute3 { get; set; }



        public string HomePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(HomeDrive) && string.IsNullOrWhiteSpace(HomeDirectory))
                    return "—";

                if (!string.IsNullOrWhiteSpace(HomeDrive) && !string.IsNullOrWhiteSpace(HomeDirectory))
                    return $"📁{HomeDrive}{HomeDirectory}";

                return HomeDrive ?? HomeDirectory!;
            }
        }
        public string? HomeDirectory { get; set; }
        public string? HomeDrive { get; set; }







        public string LogonInfo
        {
            get
            {
                var last = LastLogonTimestamp.HasValue
                    ? LastLogonTimestamp.Value.ToString("dd.MM.yyyy HH:mm")
                    : "невідомо";

                var count = LogonCount.HasValue
                    ? LogonCount.Value.ToString()
                    : "0";

                return $"🕒 {last} (≈) | 🔢 {count} разів";
            }
        }
        public DateTime? LastLogonTimestamp { get; set; }
        public int? LogonCount { get; set; }





        public DateTime? WhenCreated { get; set; }


        public DateTime? PwdLastSet { get; set; }
        // Вираховує скільки днів пройшло після зміни пароля
        public int? PasswordAgeDays => PwdLastSet.HasValue
                ? (DateTime.Now - PwdLastSet.Value).Days
                : null;



        public string SecurityInfo
        {
            get
            {
                var lockout = LockoutTime.HasValue && LockoutTime > DateTime.MinValue
                    ? LockoutTime.Value.ToString("dd.MM.yyyy HH:mm")
                    : "не заблокований";

                return $"❌ {BadPwdCount} разів невірно введений пароль   | 🔒 {lockout}";
            }
        }
        public DateTime? LockoutTime { get; set; }
        public int? BadPwdCount { get; set; }





        public string? ObjectSid { get; set; }



        public IEnumerable<string?> PhoneList => new[] { Phone, Mobile, IpPhone }
        .Where(x => !string.IsNullOrWhiteSpace(x));

        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? IpPhone { get; set; }




        public string FullAddress => string.Join(", ", new[] { Street, City, Sstate, PostalCode, Country }
        .Where(x => !string.IsNullOrWhiteSpace(x)));
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Sstate { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? CountryCode { get; set; }




    }
}