using System;
using EasySaveApp.ViewModels;
using EasySaveApp.Services;
using EasySaveApp.Models;

namespace EasySaveApp.Views
{
    public class ConsoleView
    {
        private BackupManagerViewModel _vm;
        private LanguageService _lang;

        public ConsoleView(BackupManagerViewModel vm, LanguageService lang)
        {
            _vm = vm;
            _lang = lang;
        }

        // 1. Affiche le menu principal avec les textes du JSON
        public void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine(_lang.Get("menu.title"));
            Console.WriteLine(_lang.Get("menu.list"));      // Lister les travaux
            Console.WriteLine(_lang.Get("menu.add"));       // Ajouter un travail
            Console.WriteLine(_lang.Get("menu.execute.one")); // Executer un travail
            Console.WriteLine(_lang.Get("menu.language"));  // Changer la langue
            Console.WriteLine(_lang.Get("menu.exit"));      // Quitter
            Console.WriteLine("---------------------");
            Console.Write(_lang.Get("menu.choice") + " ");
        }

        // 2. Affiche la liste des travaux configurés
        public void ShowJobsList()
        {
            var jobs = _vm.GetJobs();
            if (jobs.Count == 0)
            {
                Console.WriteLine("\n" + _lang.Get("no.jobs"));
                return;
            }

            Console.WriteLine("\n" + _lang.Get("menu.list") + " :");
            for (int i = 0; i < jobs.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {jobs[i].Name} | {jobs[i].Type} | {jobs[i].SourcePath} -> {jobs[i].TargetPath}");
            }
        }

        // 3. Formulaire pour créer un nouveau travail (Max 5)
        public void PromptNewJob()
        {
            if (_vm.GetJobs().Count >= 5)
            {
                Console.WriteLine("\n" + _lang.Get("job.max.reached"));
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n--- " + _lang.Get("menu.add") + " ---");

            // Demande le nom
            Console.Write(_lang.Get("job.name") + " ");
            string name = Console.ReadLine();

            // Demande le dossier source
            Console.Write(_lang.Get("job.source") + " ");
            string source = Console.ReadLine();

            // Demande le dossier cible
            Console.Write(_lang.Get("job.target") + " ");
            string target = Console.ReadLine();

            // Demande le type (Complet ou Différentiel)
            Console.Write(_lang.Get("job.type") + " (1: Full, 2: Diff): ");
            string typeInput = Console.ReadLine();
            BackupType type = (typeInput == "2") ? BackupType.Differential : BackupType.Full;

            // Ajout via le ViewModel
            _vm.AddJob(name, source, target, type);
            Console.WriteLine("\n" + _lang.Get("job.added"));
            Console.ReadKey();
        }

        // 4. Affiche un message d'erreur pour les entrées invalides
        public void ShowInvalidInput()
        {
            Console.WriteLine(_lang.Get("invalid.input"));
            Console.ReadKey();
        }
    }
}