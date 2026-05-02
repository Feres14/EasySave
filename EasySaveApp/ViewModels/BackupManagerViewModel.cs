using EasySaveApp.Models;
using EasySaveApp.Services;

namespace EasySaveApp.ViewModels
{
    public class BackupManagerViewModel
    {
        private List<BackupJob> _jobs;
        private ConfigService _config = new ConfigService();
        private BackupService _service = new BackupService();

        public BackupManagerViewModel() { _jobs = _config.Load(); } // Charge les jobs au début
        public List<BackupJob> GetJobs() => _jobs;

        public void AddJob(string n, string s, string t, BackupType ty)
        {
            if (_jobs.Count < 5) { _jobs.Add(new BackupJob(n, s, t, ty)); _config.Save(_jobs); }
        }

        public void ExecuteJob(int i) { if (i >= 0 && i < _jobs.Count) _service.Execute(_jobs[i]); }
    }
}