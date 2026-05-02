namespace EasySaveApp.Models
{
    public enum BackupType { Full, Differential }
    public class BackupJob
    {
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string TargetPath { get; set; }
        public BackupType Type { get; set; }

        public BackupJob() { } // Constructeur vide pour le fichier json
        public BackupJob(string n, string s, string t, BackupType ty)
        {
            this.Name = n; 
            this.SourcePath = s; 
            this.TargetPath = t; 
            this.Type = ty;
        }
    }
}