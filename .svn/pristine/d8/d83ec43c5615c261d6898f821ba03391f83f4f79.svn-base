using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Core.Services.Util
{
    public class Base64
    {
        public static string ToBase64String(byte[] data)
        {
            return Convert.ToBase64String(data);
        }

        /// <summary>
        /// Ref. https://datatracker.ietf.org/doc/html/draft-ietf-jose-json-web-signature-08#appendix-C
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string ToBase64UrlString(byte[] data)
        {
            string s = ToBase64String(data);
            s = s.Split('=')[0]; // Remove any trailing '='s
            s = s.Replace('+', '-'); // 62nd char of encoding
            s = s.Replace('/', '_'); // 63rd char of encoding
            return s;
        }

        public static byte[] FromBase64String(string base64String)
        {
            return Convert.FromBase64String(base64String);
        }

        /// <summary>
        /// Ref. https://datatracker.ietf.org/doc/html/draft-ietf-jose-json-web-signature-08#appendix-C
        /// </summary>
        /// <param name="base64UrlString"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static byte[] FromBase64UrlString(string base64UrlString)
        {
            string s = base64UrlString;
            s = s.Replace('-', '+'); // 62nd char of encoding
            s = s.Replace('_', '/'); // 63rd char of encoding
            switch (s.Length % 4) // Pad with trailing '='s
            {
                case 0: break; // No pad chars in this case
                case 2: s += "=="; break; // Two pad chars
                case 3: s += "="; break; // One pad char
                default: throw new ArgumentException("錯誤的Base64Url字串。");
            }
            return FromBase64String(s); // Standard base64 decoder
        }
    }
}
