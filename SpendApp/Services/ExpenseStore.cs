using System.Collections.Generic;
using System.Linq;
using SpendApp.Models;
using System.IO;
using System.Text.Json;
using System;

namespace SpendApp.Services
{
    // File-backed store for demo purposes.
    public static class ExpenseStore
    {
        private static readonly List<Expense> _items = new List<Expense>();
        private static int _nextId = 1;
        private static readonly object _lock = new object();
        private static readonly string _filePath;

        static ExpenseStore()
        {
            // Store expenses next to the app binaries so it works for development and deployment.
            _filePath = Path.Combine(AppContext.BaseDirectory, "expenses.json");

            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    var loaded = JsonSerializer.Deserialize<List<Expense>>(json);
                    if (loaded != null && loaded.Count > 0)
                    {
                        _items.AddRange(loaded);
                        _nextId = _items.Max(x => x.Id) + 1;
                    }
                }
            }
            catch
            {
                // If load fails, ignore and start with empty list.
            }
        }

        private static void SaveToFile()
        {
            try
            {
                var json = JsonSerializer.Serialize(_items);
                File.WriteAllText(_filePath, json);
            }
            catch
            {
                // Ignore write failures for simplicity. In real apps, log the error.
            }
        }

        public static IEnumerable<Expense> GetAll()
        {
            lock (_lock)
            {
                // Return a copy to avoid external modification
                return _items.Select(e => new Expense { Id = e.Id, Description = e.Description, value = e.value }).ToList();
            }
        }

        public static Expense? GetById(int id)
        {
            lock (_lock)
            {
                var e = _items.FirstOrDefault(x => x.Id == id);
                if (e == null) return null;
                return new Expense { Id = e.Id, Description = e.Description, value = e.value };
            }
        }

        public static Expense Add(Expense expense)
        {
            lock (_lock)
            {
                var copy = new Expense { Id = _nextId++, Description = expense.Description, value = expense.value };
                _items.Add(copy);
                SaveToFile();
                return copy;
            }
        }

        public static void Update(Expense expense)
        {
            lock (_lock)
            {
                var existing = _items.FirstOrDefault(x => x.Id == expense.Id);
                if (existing == null) return;
                existing.Description = expense.Description;
                existing.value = expense.value;
                SaveToFile();
            }
        }

        public static void Delete(int id)
        {
            lock (_lock)
            {
                var existing = _items.FirstOrDefault(x => x.Id == id);
                if (existing != null)
                {
                    _items.Remove(existing);
                    SaveToFile();
                }
            }
        }
    }
}
