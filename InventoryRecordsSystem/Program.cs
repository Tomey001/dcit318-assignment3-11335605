using System;
using InventoryRecordsSystem.App;

namespace InventoryRecordsSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "inventory_data.json";
            var app = new InventoryApp(filePath);

            Console.WriteLine("Seeding sample data...");
            app.SeedSampleData();

            Console.WriteLine("Saving data to file...");
            app.SaveData();

            Console.WriteLine("Simulating new session: clearing memory...");
            app = new InventoryApp(filePath);

            Console.WriteLine("Loading data from file...");
            app.LoadData();

            Console.WriteLine("Printing all inventory items:");
            app.PrintAllItems();
        }
    }
}
