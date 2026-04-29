using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace MoneyTracker
{
    public static class Storage
    {
        private static List<Transaction> _transactions = new List<Transaction>();
        private static int _nextId = 1;
        private static readonly string DataFile = "transactions.json";

        public static void Load()
        {
            if (File.Exists(DataFile))
            {
                string json = File.ReadAllText(DataFile);
                var data = JsonConvert.DeserializeObject<StorageData>(json);
                if (data != null)
                {
                    _transactions = data.Transactions ?? new List<Transaction>();
                    _nextId = data.NextId;
                }
            }
        }

        public static void Save()
        {
            var data = new StorageData { Transactions = _transactions, NextId = _nextId };
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(DataFile, json);
        }

        public static List<Transaction> GetAllTransactions()
        {
            return _transactions.OrderByDescending(t => t.Date).ToList();
        }

        public static void AddTransaction(Transaction t)
        {
            t.Id = _nextId++;
            _transactions.Add(t);
            Save();
        }

        public static void UpdateTransaction(Transaction t)
        {
            var existing = _transactions.FirstOrDefault(x => x.Id == t.Id);
            if (existing != null)
            {
                existing.Date = t.Date;
                existing.Amount = t.Amount;
                existing.Type = t.Type;
                existing.Category = t.Category;
                existing.Note = t.Note;
                Save();
            }
        }

        public static void DeleteTransaction(int id)
        {
            _transactions.RemoveAll(x => x.Id == id);
            Save();
        }

        public static decimal GetBalance()
        {
            decimal income = _transactions.Where(t => t.Type == "Доход").Sum(t => t.Amount);
            decimal expense = _transactions.Where(t => t.Type == "Расход").Sum(t => t.Amount);
            return income - expense;
        }

        private class StorageData
        {
            public List<Transaction> Transactions { get; set; }
            public int NextId { get; set; }
        }
    }
}