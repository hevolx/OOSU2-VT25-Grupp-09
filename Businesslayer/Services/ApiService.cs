using Entities.Model;
using System.Text.Json;

namespace Businesslayer.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://randomapi.com/")
            };
        }

        public async Task<(Coach coach, Member member)> GetCoachAndMemberAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/c5ea502dda59326398ae4acc96a8ee19");
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"API returned status code: {response.StatusCode}");
                }
                var jsonString = await response.Content.ReadAsStringAsync();
                Console.WriteLine("API Response: " + jsonString); // Log the response for debugging
                using (JsonDocument doc = JsonDocument.Parse(jsonString))
                {
                    var root = doc.RootElement;
                    var result = root.GetProperty("results")[0];
                    var coachData = result.GetProperty("Coach");
                    var memberData = result.GetProperty("Member");

                    var coach = new Coach
                    {
                        FirstName = coachData.GetProperty("FirstName").GetString(),
                        LastName = coachData.GetProperty("LastName").GetString(),
                        UserName = coachData.GetProperty("UserName").GetString(),
                        Password = coachData.GetProperty("Password").GetString(),
                        Specialization = coachData.GetProperty("Specialization").GetString(),
                        UserPicture = coachData.GetProperty("Picture").GetString()
                    };

                    var member = new Member
                    {
                        FirstName = memberData.GetProperty("FirstName").GetString(),
                        LastName = memberData.GetProperty("LastName").GetString(),
                        UserName = memberData.GetProperty("UserName").GetString(),
                        Password = memberData.GetProperty("Password").GetString(),
                        DateOfBirth = DateTime.Parse(memberData.GetProperty("DateOfBirth").GetString()),
                        PhoneNumber = memberData.GetProperty("PhoneNumber").GetString(),
                        Email = memberData.GetProperty("Email").GetString(),
                        PaymentStatus = memberData.GetProperty("PaymentStatus").GetBoolean(),
                        Weight = memberData.GetProperty("Weight").GetDouble(),
                        UserPicture = memberData.GetProperty("Picture").GetString()
                    };

                    return (coach, member);
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Failed to fetch data from the API.", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Failed to parse API response: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"An unexpected error occurred: {ex.Message}", ex);
            }
        }

    }
}
