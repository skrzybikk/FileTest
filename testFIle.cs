try
{
    if (File.Exists("./Test.txt"))
    {
        File.AppendAllText("./Test.txt", "11");
    }
    else
    {
        File.WriteAllText("./Test.txt", "kk\n");
    }
    Console.WriteLine();
    string Plik = File.ReadAllText("./Test.txt");
    Console.WriteLine(Plik);
    Console.WriteLine($"liczba: {int.Parse(Plik)}");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Nie znaleziono pliku: {ex.Message}");
}
catch (FormatException ex)
{
    Console.WriteLine($"Nie można przekonwertować na liczbę: {ex.Message}");
}
