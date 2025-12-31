using System.Text.Json;

namespace PharmacyApp.Utilities
{
    public static class  JsonHelper
    {
        public static List<T> ReadFile<T>(string path)
        {
            if (!File.Exists(path))
                return new List<T>();

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public static void WriteFile<T>(string path, List<T> data)
        {
            File.WriteAllText(path,
                JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true
                }));
        }
    }
}
