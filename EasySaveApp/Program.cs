using System;
using System.Collections.Generic;
using EasySaveApp.Models;
using EasySaveApp.Services;
using EasySaveApp.ViewModels;
using EasySaveApp.Views;

namespace EasySaveApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. INITIALISATION DES COMPOSANTS (Architecture MVVM)
            LanguageService langService = new LanguageService();
            BackupManagerViewModel vm = new BackupManagerViewModel();
            ConsoleView view = new ConsoleView(vm, langService);

            // 2. GESTION DE LA LIGNE DE COMMANDE (CLI)
            // Exemple : EasySave.exe 1-3 ou EasySave.exe 1;3
            if (args.Length > 0)
            {
                ExecuteCommandLine(args[0], vm);
                return; // On arrête le programme après l'exécution CLI
            }

            // 3. BOUCLE DU MENU INTERACTIF
            bool running = true;
            while (running)
            {
                view.DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Lister les travaux
                        view.ShowJobsList();
                        Console.WriteLine("\nPress any key...");
                        Console.ReadKey();
                        break;

                    case "2": // Ajouter un travail
                        view.PromptNewJob();
                        break;

                    case "3": // Exécuter un/des travaux
                        view.ShowJobsList();
                        Console.Write("\n" + langService.Get("job.enter.id") + " ");
                        string input = Console.ReadLine();
                        ExecuteCommandLine(input, vm); // On réutilise la logique CLI pour le choix
                        Console.WriteLine("\n" + langService.Get("job.done"));
                        Console.ReadKey();
                        break;

                    case "4": // Changer la langue
                        Console.Write(langService.Get("language.choose") + " (en/fr): ");
                        langService.SetLanguage(Console.ReadLine());
                        Console.WriteLine(langService.Get("language.changed"));
                        Console.ReadKey();
                        break;

                    case "5": // Quitter
                        running = false;
                        break;

                    default:
                        Console.WriteLine(langService.Get("invalid.input"));
                        Console.ReadKey();
                        break;
                }
            }
        }

        /// <summary>
        /// Logique pour interpréter les commandes type "1-3" ou "1;3"
        /// </summary>
        static void ExecuteCommandLine(string input, BackupManagerViewModel vm)
        {
            try
            {
                List<int> indexesToRun = new List<int>();

                if (input.Contains("-")) // Cas d'une plage : 1-3
                {
                    var parts = input.Split('-');
                    int start = int.Parse(parts[0]);
                    int end = int.Parse(parts[1]);
                    for (int i = start; i <= end; i++) indexesToRun.Add(i - 1);
                }
                else if (input.Contains(";")) // Cas d'une liste : 1;3;5
                {
                    var parts = input.Split(';');
                    foreach (var p in parts) indexesToRun.Add(int.Parse(p) - 1);
                }
                else // Cas d'un seul chiffre : 1
                {
                    indexesToRun.Add(int.Parse(input) - 1);
                }

                // Exécution séquentielle des travaux demandés
                foreach (int index in indexesToRun)
                {
                    vm.ExecuteJob(index);
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error: Invalid job sequence format.");
            }
        }
    }
}