using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using NPOI.Util.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using System.Web;

namespace SimplCommerce.Module.Core.Services
{
    public abstract class AbstractEcPayService
    {
        protected string RetuenServerUrl;
        protected string ServerUrl;
        protected string MerchantID;
        protected string HashKey;
        protected string HashIV;
        protected string NotifyEmailF;
        protected string NotifyEmail;
        protected string NotifyPhone;

        protected int GetTimestamp()
        {
            return (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
        }

        protected string EncryptData(string data)
        {
            data = Uri.EscapeDataString(data);
            byte[] cipherData = Cipher(true, Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(cipherData);
        }

        protected string DecryptData(string encString)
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
            return cipher.DoFinal(data);
        }
    }
}
