using Gym.Entity;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gym.DataSeeding
{
    public class GymDataSeeding
    {
        public static async Task SeedingAsync(GymContext gymContext , string seedpath,CancellationToken ct = default)
        {
            try
            {
                if (!gymContext.Plans.Any())
                {
                    var plans = LoadFromJsonFile<Plan>(seedpath, "Plans.json");
                    gymContext.Plans.AddRange(plans);
                    await gymContext.SaveChangesAsync();

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private static IEnumerable<T>LoadFromJsonFile<T>(string path,string Filename)
        {
            var filepath=Path.Combine(path,Filename);
            if (!File.Exists(filepath))
            {
                throw new FileNotFoundException("File Not Found");
            }
           var jsondata= File.ReadAllText(filepath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

           return JsonSerializer.Deserialize<IEnumerable<T>>(jsondata)??[];
        }
    }
}
