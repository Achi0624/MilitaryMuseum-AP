using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;

namespace SimplCommerce.Module.Core.Services
{
    public class FirebaseMessagingService : IFirebaseMessagingService
    {
        public async Task<string> SendMessageAsync(string receiverToken, string title, string body, int nonReadCount = 0)
        {
            var message = new Message()
            {
                Token = receiverToken,
                Data = new Dictionary<string, string>
                {
                    { "title", title },
                    { "content", body },
                    { "badge", nonReadCount.ToString() }
                },
                Android = new AndroidConfig() {
                    Priority = Priority.High,
                    Data = new Dictionary<string, string>
                    {
                        { "title", title },
                        { "content", body },
                        { "badge", nonReadCount.ToString() }
                    }
                },
                Apns = new ApnsConfig()
                {
                    Aps = new Aps
                    {
                        Alert = new ApsAlert
                        {
                            Title = title,
                            Body = body
                        },
                        CustomData = new Dictionary<string, object>
                        {
                            { "title", title },
                            { "content", body }
                        },
                        Badge = nonReadCount
                    }
                }
            };

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("發送訊息時發生錯誤：" + ex.Message);
                return null;
            }
        }
    }
}
