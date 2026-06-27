using System;
using System.Collections;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using NPOI.Util.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Microsoft.AspNetCore.DataProtection;
using NPOI.XSSF.UserModel;

namespace SimplCommerce.Module.Core.Services.Util
{
    public static class EncryptionTool
    {
        public const string BearerPrefix = "Bearer ";

        /// <summary>
        /// 將輸入字串轉為Base64 URL可使用加密字串
        /// </summary>
        /// <param name="inputText">input text</param>
        /// <returns>encrypt string</returns>
        private static string Base64ToEncrypt(string inputText)
        {
            Byte[]  bytesEncode = Encoding.UTF8.GetBytes(inputText); //取得 UTF8 2進位 Byte
            string outputText = Convert.ToBase64String(bytesEncode); // 轉換 Base64 索引表
            outputText = outputText.Split('=')[0]; // Remove any trailing '='s
            outputText = outputText.Replace('+', '-'); // 62nd char of encoding
            outputText = outputText.Replace('/', '_');
            return outputText;
        }

        /// <summary>
        /// 將輸入的加密字串透過Base64 URL轉回原文
        /// </summary>
        /// <param name="inputText">encrypt string</param>
        /// <returns>original string</returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private static string Base64ToDecrypt(string inputText)
        {
            string encryptText = inputText;
            encryptText = encryptText.Replace('-', '+'); // 62nd char of encoding
            encryptText = encryptText.Replace('_', '/'); // 63rd char of encoding
            switch (encryptText.Length % 4) // Pad with trailing '='s
            {
                case 0:
                    break; // No pad chars in this case
                case 2:
                    encryptText += "==";
                    break; // Two pad chars
                case 3:
                    encryptText += "=";
                    break; // One pad char
                default:
                    throw new ArgumentOutOfRangeException(nameof(encryptText), "Illegal base64url string!");
            }
            Byte[] bytesDecode = Convert.FromBase64String(encryptText); // 還原 Byte
            string outputText = Encoding.UTF8.GetString(bytesDecode); // 還原 UTF8 字元
            return outputText;
        }

        /// <summary>
        /// 依據平台AesKey & Secret組成AesKey，並對輸入字串進行加密
        /// </summary>
        /// <param name="apiKey">平台apiKey</param>
        /// <param name="secret">平台secret</param>
        /// <param name="inputText">需加密字串</param>
        /// <returns>加密後字串</returns>
        public static string EncryptWithPlatformAuth(string apiKey, string secret, string inputText)
        {
            if (string.IsNullOrEmpty(inputText))
            {
                return inputText;
            } 
            else
            {
                string combine = $"{apiKey}{secret}";
                byte[] aesKey = Encoding.UTF8.GetBytes(combine.Substring(0, 32));
                Aes256Gcm.Raw raw = new Aes256Gcm.Raw(aesKey);
                return Aes256Gcm.String.EncryptToBase64String(raw, inputText);
            }
        }

        /// <summary>
        /// 依據平台AesKey & Secret組成AesKey，並對輸入字串進行解密
        /// </summary>
        /// <param name="apiKey">平台apiKey</param>
        /// <param name="secret">平台secret</param>
        /// <param name="encryptText">需解密字串</param>
        /// <returns>解密後字串</returns>
        public static string DecryptWithPlatformAuth(string apiKey, string secret, string encryptText)
        {
            if (string.IsNullOrEmpty(encryptText))
            {
                return encryptText;
            }
            else
            {
                string combine = $"{apiKey}{secret}";
                byte[] aesKey = Encoding.UTF8.GetBytes(combine.Substring(0, 32));
                Aes256Gcm.Raw raw = new Aes256Gcm.Raw(aesKey);
                return Aes256Gcm.String.DecryptFromBase64String(raw, encryptText);
            }
        }

        /// <summary>
        /// 依據傳入的IV與KEY透過Aes256CBC加密
        /// </summary>
        /// <param name="iv">iv</param>
        /// <param name="key">key</param>
        /// <param name="inputText">須加密字串</param>
        /// <returns>加密密文</returns>
        public static string EncryptWithAes256CBC(string iv, string key, string inputText, bool isUriEscape = false)
        {
            if (string.IsNullOrEmpty(inputText))
            {
                return inputText;
            }
            else
            {
                Aes256CBC aes256CBC = new Aes256CBC(key, iv);
                return aes256CBC.EncryptData(inputText, isUriEscape);
            }
        }

        /// <summary>
        /// 依據傳入的IV與KEY透過Aes256CBC解密
        /// </summary>
        /// <param name="iv">iv</param>
        /// <param name="key">key</param>
        /// <param name="encryptText">加密密文</param>
        /// <returns>解密後明文</returns>
        public static string DecryptWithAes256CBC(string iv, string key, string encryptText)
        {
            if (string.IsNullOrEmpty(encryptText))
            {
                return encryptText;
            }
            else
            {
                Aes256CBC aes256CBC = new Aes256CBC(key, iv);
                return aes256CBC.DecryptData(encryptText);
            }
        }

        /// <summary>
        /// 以Sha256withRAS方式建立簽章
        /// </summary>
        /// <param name="privateKey">Key</param>
        /// <param name="inputText">需簽署的內文</param>
        /// <returns>簽署後結果</returns>
        public static string SignWithSHA256RSA(string privateKey, string inputText)
        {
            RSA rsa = RSA.Create();
            rsa.ImportRSAPrivateKey(Convert.FromBase64String(privateKey), out _);
            byte[] byToSign = Encoding.UTF8.GetBytes(inputText);
            byte[] bySigned = rsa.SignData(byToSign, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);      //SHA256簽署（JAVA的SHA256withRSA，簽章結果為Byte）
            string strSigned = Convert.ToBase64String(bySigned);                                                //Byte to String（base64）

            return strSigned;
        }

        public static bool VerifySignWithSHA256RSA(string publicKey, string strSigned, string encStr)
        {
            RSA rsa = RSA.Create();
            rsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out var _);
            byte[] bySigned = Convert.FromBase64String(strSigned);
            byte[] dataToVerify = Encoding.UTF8.GetBytes(encStr);
            return rsa.VerifyData(dataToVerify, bySigned, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }


        /// <summary>
        /// 產生JWT Code
        /// </summary>
        /// <param name="fileID">GUID</param>
        /// <param name="currentTime">當前時間</param>
        /// <returns>JWT Code</returns>
        public static string JWTEncoder(Guid fileID, DateTime currentTime, int expireMinute)
        {
            //System.Diagnostics.Debug.WriteLine($"----- fileID: {fileID.ToString()}, currentTime: {currentTime.ToString("yyyy-MM-dd HH:mm:ss")}");
            oJWT_Header header = new oJWT_Header();
            header.alg = "HS256";
            header.typ = "JWT";

            oJWT_Payload payload = new oJWT_Payload();
            DateTimeOffset now = new DateTimeOffset(currentTime);
            long unixTimestamp = now.ToUnixTimeSeconds();
            long unixTimestamp_exp = now.AddMinutes(expireMinute).ToUnixTimeSeconds();
            payload.iat = unixTimestamp;
            payload.exp = unixTimestamp_exp;
            payload.id = fileID;

            string json_header = JsonConvert.SerializeObject(header, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            byte[] b_header = Encoding.UTF8.GetBytes(json_header);
            string b64_header = Convert.ToBase64String(b_header);

            string json_payload = JsonConvert.SerializeObject(payload, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            byte[] b_pl = Encoding.UTF8.GetBytes(json_payload);
            string b64_payload = Convert.ToBase64String(b_pl);

            string encryptSignature = ComputeHMACSHA256(b64_header + b64_payload, b64_payload + payload.id);
            string token = b64_header + "." + b64_payload + "." + encryptSignature;

            return token;
        }

        /// <summary>
        /// SHA256加密字串
        /// </summary>
        /// <param name="data">data</param>
        /// <param name="key">key</param>
        /// <returns>加密字串</returns>
        public static string ComputeHMACSHA256(string data, string key)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            using (var hmacSHA = new HMACSHA256(keyBytes))
            {
                var dataBytes = Encoding.UTF8.GetBytes(data);
                var hash = hmacSHA.ComputeHash(dataBytes, 0, dataBytes.Length);
                return BitConverter.ToString(hash).Replace("-", "").ToUpper();
            }
        }

        /// <summary>
        /// 判斷JWT是否有效
        /// </summary>
        /// <param name="JWT">JWT Code</param>
        /// <returns>true: JWT有效; false: JWT無效（可能過期或驗證不通過）</returns>
        public static bool JWTDecoder(string JWT)
        {
            //System.Diagnostics.Debug.WriteLine($"----- JWT: {JWT}");
            string[] ary = JWT.Split('.');
            if (ary.Length != 3) return false;
            else
            {
                string b64_header = ary[0];
                string b64_payload = ary[1];
                string Signature = ary[2];

                Byte[] ary_header = Convert.FromBase64String(b64_header);
                string json_header = Encoding.UTF8.GetString(ary_header);
                oJWT_Header header = JsonConvert.DeserializeObject<oJWT_Header>(json_header);

                Byte[] ary_payload = Convert.FromBase64String(b64_payload);
                string json_pl = Encoding.UTF8.GetString(ary_payload);
                oJWT_Payload payload = JsonConvert.DeserializeObject<oJWT_Payload>(json_pl);

                string encryptSignature = ComputeHMACSHA256(b64_header + b64_payload, b64_payload + payload.id);

                if (!Signature.Equals(encryptSignature)) return false;

                long exp = payload.exp;
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (now > exp) return false;
            }
            return true;
        }

        /// <summary>
        /// 依指定長度產生隨機字串
        /// </summary>
        /// <param name="keyLength">需要字串長度</param>
        /// <returns>隨機字串</returns>
        public static string GetRandamKey(int keyLength)
        {
            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            var random = new Random();
            var randomString = new string(Enumerable.Repeat(chars, keyLength).Select(s => s[random.Next(s.Length)]).ToArray());
            return randomString;
        }

        /// <summary>
        /// 依指定長度產生隨機字串(只有大寫)
        /// </summary>
        /// <param name="keyLength">需要字串長度</param>
        /// <returns>隨機字串</returns>
        public static string GetRandamUpperKey(int keyLength)
        {
            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var random = new Random();
            var randomString = new string(Enumerable.Repeat(chars, keyLength).Select(s => s[random.Next(s.Length)]).ToArray());
            return randomString;
        }

        public class Aes256CBC
        {
            private string HashKey;
            private string HashIV;

            public Aes256CBC(string HashKey, string HashIV) {
                this.HashKey = HashKey;
                this.HashIV = HashIV;
            }

            public string EncryptData(string data, bool isUriEscape)
            {
                data = isUriEscape ? Uri.EscapeDataString(data) : data;
                byte[] cipherData = Cipher(true, Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(cipherData);
            }

            public string DecryptData(string encString)
            {
                byte[] data = Convert.FromBase64String(encString);
                byte[] cipherData = Cipher(false, data);
                return HttpUtility.UrlDecode(Encoding.UTF8.GetString(cipherData));
            }

            private byte[] Cipher(bool forEncryption, byte[] data)
            {
                byte[] aesKey = Encoding.UTF8.GetBytes(HashKey);
                byte[] iv = Encoding.UTF8.GetBytes(HashIV);
                IBufferedCipher cipher = CipherUtilities.GetCipher("AES/CBC/PKCS7");
                cipher.Init(forEncryption, new ParametersWithIV(new KeyParameter(aesKey), iv));
                //return cipher.DoFinal(data);
                return cipher.DoFinal(data, 0, data.Length);
            }
        }

        public class oJWT_Header
        {
            public string alg { get; set; }
            public string typ { get; set; }
        }

        public class oJWT_Payload
        {
            public long exp { get; set; }
            public long iat { get; set; }
            public Guid id { get; set; }
        }
    }
}
