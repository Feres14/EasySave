using System.Text.Json;

namespace EasyLog
{
    public class Logger
    {
        // Singleton 
        private static Logger _instance;
        private static readonly object _lock = new object();
        private string _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        private Logger() { 
            Directory.CreateDirectory(_logPath); 
        } // Constructeur 
        public static Logger GetInstance()
        {
            lock (_lock) { 
                if (_instance == null) _instance = new Logger(); return _instance; 
            }
        }

        // Écrit une ligne de log dans le fichier json du jour
        public void WriteDailyLog(string job, string src, string dst, long size, double time)
        {
            var entry = new { Timestamp = DateTime.Now, Job = job, Src = src, Dst = dst, Size = size, TimeMs = time };
            string file = Path.Combine(_logPath, DateTime.Now.ToString("yyyy-MM-dd") + ".json");

            // Charge les logs existants ou crée une nouvelle liste

            List<object> list = File.Exists(file) ? JsonSerializer.Deserialize<List<object>>(File.ReadAllText(file)) : new List<object>();
            list.Add(entry); // Ajoute le nouveau log

            // Sauvegarde avec une belle mise en forme (Indented)
            File.WriteAllText(file, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}