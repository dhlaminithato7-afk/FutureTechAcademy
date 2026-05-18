using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace FutureTechAcademy.Models
{
    public class FirebaseAuthService
    {
        private static string apiKey = "YOUR_FIREBASE_API_KEY";

        public static async Task<string> Login(string email, string password)
        {
            using (var client = new HttpClient())
            {
                var payload = new
                {
                    email = email,
                    password = password,
                    returnSecureToken = true
                };

                var json = JsonConvert.SerializeObject(payload);

                var response = await client.PostAsync(
                    $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={apiKey}",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return null;

                dynamic data = JsonConvert.DeserializeObject(result);
                return data.idToken;
            }
        }
    }
}