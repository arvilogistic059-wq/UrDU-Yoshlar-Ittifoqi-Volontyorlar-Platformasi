using UrduYoshlarServer;

string root = Path.Combine(Path.GetTempPath(), "urdu-data-safety-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
try
{
    foreach (string present in new[] { "users", "settings", "events" })
    {
        string dir = Path.Combine(root, present);
        Directory.CreateDirectory(dir);
        string original = Path.Combine(dir, present + ".json");
        File.WriteAllText(original, "{\"keep\":true}");
        try { new Database(dir); throw new Exception("Partial data was accepted: " + present); }
        catch (InvalidOperationException) { }
        if (File.ReadAllText(original) != "{\"keep\":true}" || Directory.GetFiles(dir, "*.json").Length != 1)
            throw new Exception("Partial database was changed: " + present);
    }
    var folder = Path.Combine(root, "journal");
    var journal = Path.Combine(folder, ".transaction.json");
    var orders = Path.Combine(folder, "orders.json");
    using (var db = new Database(folder))
    {
        try { using var other = new Database(folder); throw new Exception("Second writer accepted"); }
        catch (IOException) { }
        db.EnterWrite();
        db.Users.Clear();
        db.ExitWrite();
        if (db.Users.Count == 0) throw new Exception("Rollback failed");
        // Force a real I/O failure after users.json has been replaced.
        File.Move(orders, orders + ".old");
        Directory.CreateDirectory(orders);
        db.EnterWrite();
        db.Users[0]["coins"] = 321;
        db.Orders.Add(new() { ["id"] = "test" });
        try { db.CommitPending(); throw new Exception("Expected I/O failure"); }
        catch (IOException) { }
        finally { db.ExitWrite(); }
        if (!db.RequiresRecovery || !File.Exists(journal) || !File.ReadAllText(Path.Combine(folder, "users.json")).Contains("\"coins\":321")) throw new Exception("Missing journal");
        try { db.EnterRead(); throw new Exception("Faulted database readable"); }
        catch (IOException) { }
    }
    Directory.Delete(orders);
    File.Move(orders + ".old", orders);
    using (var recovered = new Database(folder))
        if (File.Exists(journal) || JsonHelper.Int(recovered.Users[0], "coins") != 321 ||
            recovered.Orders.Single()["id"].ToString() != "test") throw new Exception("Replay failed");
    string before = File.ReadAllText(orders);
    File.WriteAllText(journal, JsonHelper.Serialize(new { orders = "[]", users = "[null]" }));
    try { using var broken = new Database(folder); throw new Exception("Invalid journal accepted"); }
    catch (InvalidDataException) { }
    if (File.ReadAllText(orders) != before) throw new Exception("Invalid replay modified files");
    Console.WriteLine("Lock, rollback, interrupted commit and journal validation: passed");
    Console.WriteLine("Partial databases remain untouched: passed");
}
finally { Directory.Delete(root, true); }
