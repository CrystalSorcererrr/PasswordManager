using PasswordManager.Models;
using System;
using System.Linq;

namespace PasswordManager.Services
{
    public class PasswordService
    {
        private readonly string filePath = "passwords.txt";

        public List<PasswordEntry> Passwords { get; private set; }

        public PasswordService()
        {
            Passwords = new List<PasswordEntry>();

            LoadFromFile();
        }

        public void AddPassword(PasswordEntry entry)
        {
            Passwords.Add(entry);

            SaveToFile();
        }

        private void SaveToFile()
        {
            using StreamWriter writer =
                new StreamWriter(filePath);

            foreach (var item in Passwords)
            {
                writer.WriteLine(
                    $"{item.Site};{item.Login};{item.Password}");
            }
        }

        private void LoadFromFile()
        {
            if (!File.Exists(filePath))
                return;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');

                if (parts.Length == 3)
                {
                    Passwords.Add(
                        new PasswordEntry
                        {
                            Site = parts[0],
                            Login = parts[1],
                            Password = parts[2]
                        });
                }
            }
        }
        public void RemovePassword(int index)
        {
            if (index >= 0 &&
                index < Passwords.Count)
            {
                Passwords.RemoveAt(index);

                SaveToFile();
            }
        }
        public PasswordEntry? FindPassword(string site)
        {
            return Passwords.FirstOrDefault(
                x => x.Site.Equals(
                    site,
                    StringComparison.OrdinalIgnoreCase));
        }
    }
}