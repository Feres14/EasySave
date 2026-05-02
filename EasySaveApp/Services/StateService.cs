using System.IO;
using System.Text.Json;
using EasySaveApp.Models;

namespace EasySaveApp.Services
{
    public class StateService
    {
        private string _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "state.json");

        public void Update(BackupState state)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_path, JsonSerializer.Serialize(state, options));
        }
    }
}