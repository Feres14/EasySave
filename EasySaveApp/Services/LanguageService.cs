using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace EasySaveApp.Services
{
    public class LanguageService
    {
        private string _currentLanguage = "en"; // Langue par défaut
        private Dictionary<string, string> _translations;

        public LanguageService()
        {
            LoadLanguage(); // Charge l'anglais au démarrage
        }

        /// <summary>
        /// Charge le fichier JSON correspondant à la langue actuelle
        /// </summary>
        private void LoadLanguage()
        {
            try
            {
                // On construit le chemin vers le dossier Resources
                // AppDomain.CurrentDomain.BaseDirectory est le dossier bin/Debug/net8.0/
                string resourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", $"{_currentLanguage}.json");

                if (File.Exists(resourcePath))
                {
                    string jsonContent = File.ReadAllText(resourcePath);

                    // On transforme le JSON en dictionnaire C#
                    _translations = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent);
                }
                else
                {
                    // Si le fichier n'existe pas, on initialise un dictionnaire vide pour éviter les crashs
                    _translations = new Dictionary<string, string>();
                    Console.WriteLine($"[Warning] Language file not found: {resourcePath}");
                }
            }
            catch (Exception ex)
            {
                _translations = new Dictionary<string, string>();
                Console.WriteLine($"[Error] Failed to load language: {ex.Message}");
            }
        }

        /// <summary>
        /// Change la langue et recharge les données
        /// </summary>
        public void SetLanguage(string lang)
        {
            // Accepte "fr", "en", "FR", "EN"
            string targetLang = lang.ToLower().Trim();
            if (targetLang == "fr" || targetLang == "en")
            {
                _currentLanguage = targetLang;
                LoadLanguage();
            }
        }

        /// <summary>
        /// Récupère la traduction. Si la clé n'existe pas, retourne la clé elle-même.
        /// </summary>
        public string Get(string key)
        {
            if (_translations != null && _translations.ContainsKey(key))
            {
                return _translations[key];
            }
            return key; // Si non trouvé, retourne par exemple "menu.title"
        }
    }
}