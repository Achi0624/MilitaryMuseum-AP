using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace SimplCommerce.Module.Core.Services.Util
{
    public class Aes256Gcm
    {
        public class Raw
        {
            private const int GCM_IV_LENGTH = 0;
            private const int GCM_TAG_LENGTH = 16;
            private byte[] AES_KEY;

            public Raw(byte[] AES_KEY)
            {
                this.AES_KEY = AES_KEY;
            }
            public byte[] Encrypt(byte[] data)
            {
                byte[] iv = RandomNumberGenerator.GetBytes(GCM_IV_LENGTH);
                byte[] cipherData = Cipher(true, iv, data, 0, data.Length);

                byte[] res = new byte[iv.Length + cipherData.Length];
                Buffer.BlockCopy(iv, 0, res, 0, iv.Length);
                Buffer.BlockCopy(cipherData, 0, res, iv.Length, cipherData.Length);

                return res;
            }

            public byte[] Decrypt(byte[] data)
            {
                if (data.Length < GCM_IV_LENGTH)
                {
                    throw new ArgumentException($"資料長度必須大於{GCM_IV_LENGTH}。");
                }

                byte[] iv = new byte[GCM_IV_LENGTH];
                Buffer.BlockCopy(data, 0, iv, 0, iv.Length);

                return Cipher(false, iv, data, iv.Length, data.Length - iv.Length);
            }

            private byte[] Cipher(bool forEncryption, byte[] iv, byte[] data, int dataOffset, int dataLength)
            {
                KeyParameter key = ParameterUtilities.CreateKeyParameter("AES", AES_KEY);
                //IBufferedCipher cipher = CipherUtilities.GetCipher("AES/GCM/NoPadding");
                //cipher.Init(forEncryption, new AeadParameters(key, GCM_TAG_LENGTH * 8, iv));
                IBufferedCipher cipher = CipherUtilities.GetCipher("AES/ECB/PKCS7");
                cipher.Init(forEncryption, key);
                return cipher.DoFinal(data, dataOffset, dataLength);
            }
        }

        public class String
        {
            public static string EncryptToBase64String(Raw raw, string s)
            {
                return Base64.ToBase64String(raw.Encrypt(Encoding.UTF8.GetBytes(s)));
            }

            public static string DecryptFromBase64String(Raw raw, string base64UrlString)
            {
                return Encoding.UTF8.GetString(raw.Decrypt(Base64.FromBase64String(base64UrlString)));
            }

            public static string EncryptToBase64UrlString(Raw raw, string s)
            {
                return Base64.ToBase64UrlString(raw.Encrypt(Encoding.UTF8.GetBytes(s)));
            }

            public static string DecryptFromBase64UrlString(Raw raw, string base64UrlString)
            {
                return Encoding.UTF8.GetString(raw.Decrypt(Base64.FromBase64UrlString(base64UrlString)));
            }
        }

        public class Long
        {
            public static string EncryptToBase64String(Raw raw, long l)
            {
                return Base64.ToBase64String(raw.Encrypt(BitConverter.GetBytes(l)));
            }

            public static long DecryptFromBase64String(Raw raw, string base64UrlString)
            {
                return BitConverter.ToInt64(raw.Decrypt(Base64.FromBase64String(base64UrlString)));
            }

            public static string EncryptToBase64UrlString(Raw raw, long l)
            {
                return Base64.ToBase64UrlString(raw.Encrypt(BitConverter.GetBytes(l)));
            }

            public static long DecryptFromBase64UrlString(Raw raw, string base64UrlString)
            {
                return BitConverter.ToInt64(raw.Decrypt(Base64.FromBase64UrlString(base64UrlString)));
            }
        }
    }
}
