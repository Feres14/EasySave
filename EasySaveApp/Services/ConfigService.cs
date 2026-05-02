using System.Text.Json;
using EasySaveApp.Models;

namespace EasySaveApp.Services
{
    public class ConfigService
    {
        private string _file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public void Save(List<BackupJob> jobs) => File.WriteAllText(_file, JsonSerializer.Serialize(jobs));

        public List<BackupJob> Load()
        {
            if (!File.Exists(_file)) return new List<BackupJob>();
            return JsonSerializer.Deserialize<List<BackupJob>>(File.ReadAllText(_file));
        }
    }
}