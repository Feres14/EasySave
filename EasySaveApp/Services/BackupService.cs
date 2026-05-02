using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using EasyLog; // Utilisation de la DLL
using EasySaveApp.Models;

namespace EasySaveApp.Services
{
    public class BackupService
    {
        private StateService _stateService = new StateService();

        public void Execute(BackupJob job)
        {
            // 1. Vérification de la source
            if (!Directory.Exists(job.SourcePath))
            {
                Console.WriteLine($"Error: Source {job.SourcePath} not found.");
                return;
            }

            // 2. Préparation : Scanner tous les fichiers pour calculer le total
            string[] allFiles = Directory.GetFiles(job.SourcePath, "*.*", SearchOption.AllDirectories);
            long totalSize = 0;
            foreach (string f in allFiles) totalSize += new FileInfo(f).Length;

            // 3. Initialisation de l'état (Real-time State)
            BackupState currentState = new BackupState
            {
                JobName = job.Name,
                Status = "Active",
                TotalFiles = allFiles.Length,
                TotalSize = totalSize,
                RemainingFiles = allFiles.Length,
                RemainingSize = totalSize,
                Progress = 0
            };

            // 4. Boucle de copie (Fichier par fichier)
            for (int i = 0; i < allFiles.Length; i++)
            {
                string sourceFile = allFiles[i];

                // Calcul du chemin de destination (conserve l'arborescence)
                string relativePath = Path.GetRelativePath(job.SourcePath, sourceFile);
                string targetFile = Path.Combine(job.TargetPath, relativePath);

                // Création du dossier de destination si nécessaire
                string targetDir = Path.GetDirectoryName(targetFile);
                if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir);

                // Mesure du temps de transfert
                Stopwatch sw = Stopwatch.StartNew();
                long fileSize = new FileInfo(sourceFile).Length;

                try
                {
                    File.Copy(sourceFile, targetFile, true); // Copie réelle
                    sw.Stop();

                    // --- MISE À JOUR DE L'ÉTAT (state.json) ---
                    currentState.LastActionTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    currentState.RemainingFiles--;
                    currentState.RemainingSize -= fileSize;
                    currentState.Progress = (int)((double)(allFiles.Length - currentState.RemainingFiles) / allFiles.Length * 100);
                    currentState.CurrentSource = sourceFile;
                    currentState.CurrentDest = targetFile;

                    _stateService.Update(currentState); // Sauvegarde l'état actuel

                    // --- LOG JOURNALIER (Appel DLL EasyLog) ---
                    Logger.GetInstance().WriteDailyLog(
                        job.Name,
                        sourceFile,
                        targetFile,
                        fileSize,
                        sw.Elapsed.TotalMilliseconds
                    );
                }
                catch (Exception ex)
                {
                    // En cas d'erreur (fichier utilisé, etc.), on logue un temps négatif comme demandé
                    Logger.GetInstance().WriteDailyLog(job.Name, sourceFile, targetFile, fileSize, -1);
                    Console.WriteLine($"Error copying {sourceFile}: {ex.Message}");
                }
            }

            // 5. Fin de la sauvegarde : On repasse en Inactif
            currentState.Status = "Inactive";
            currentState.CurrentSource = "";
            currentState.CurrentDest = "";
            _stateService.Update(currentState);
        }
    }
}