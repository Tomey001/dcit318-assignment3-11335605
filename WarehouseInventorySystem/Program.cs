class Program
{
    static void Main()
    {
        var manager = new WareHouseManager();

        manager.SeedData();

        Console.WriteLine("--- Grocery Items ---");
        manager.PrintAllItems(manager.GetGroceriesRepo());

        Console.WriteLine("--- Electronic Items ---");
        manager.PrintAllItems(manager.GetElectronicsRepo());

        // Try adding duplicate
        try
        {
            manager.GetElectronicsRepo().AddItem(new ElectronicItem(1, "Tablet", 3, "Apple", 12));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Try removing non-existent item
        manager.RemoveItemById(manager.GetGroceriesRepo(), 99);

        // Try updating invalid quantity
        try
        {
            manager.GetGroceriesRepo().UpdateQuantity(1, -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}