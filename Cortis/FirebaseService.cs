using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cortis
{
    public class FirebaseService
    {
        private readonly HttpClient httpClient;

        // 네 Firebase Realtime Database 주소
        private const string FirebaseUrl =
            "https://corits-1f759-default-rtdb.firebaseio.com/";


        public FirebaseService()
        {
            httpClient = new HttpClient();
        }


        public async Task<Dictionary<string, FirebaseDevice>?>
            GetMedicalDevicesAsync()
        {
            try
            {
                string url =
                    FirebaseUrl + "medicalDevices.json";


                string json =
                    await httpClient.GetStringAsync(url);


                var options =
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };


                var devices =
                    JsonSerializer.Deserialize<
                        Dictionary<string, FirebaseDevice>>(
                            json,
                            options);


                return devices;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Firebase 오류: " + ex.Message);

                return null;
            }
        }
    }
}