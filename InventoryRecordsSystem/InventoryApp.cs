using System;
using InventoryRecordsSystem.Logger;
using InventoryRecordsSystem;
using System.Collections.Generic;

namespace InventoryRecordsSystem.App
{
    public class InventoryApp
    {
        private readonly InventoryLogger<InventoryItem> _logger;

        public InventoryApp(string filePath)
        {
            _logger = new InventoryLogger<InventoryItem>(filePath);
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Laptop", 10, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Monitor", 5, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Keyboard", 20, DateTime.Now));
            _logger.Add(new InventoryItem(4, "Mouse", 15, DateTime.Now));
            _logger.Add(new InventoryItem(5, "Printer", 3, DateTime.Now));
        }

        public void SaveData()
        {
            _logger.SaveToFile();
        }

        public void LoadData()
        {
            _logger.LoadFromFile();
        }

        public void PrintAllItems()
        {
            var items = _logger.GetAll();
            foreach (var item in items)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, DateAdded: {item.DateAdded}");
            }
        }
    }
}