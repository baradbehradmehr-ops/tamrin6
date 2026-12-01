//barad behradmehr
try
{
    Console.Clear();
    Console.Write("Tedad saat kar kargar ra vared kon: ");
    var mizankar = Convert.ToInt32(Console.ReadLine());
    var hoghoogh = mizankar * 3.5;
    Console.WriteLine($"Hoghoogh: {hoghoogh}$");
    if (hoghoogh <= 100)
    {
        Console.WriteLine($"hoghoogh khales(moaf shod): {hoghoogh}$");
    }

    if (hoghoogh > 100 && hoghoogh <= 200)
    {

        Console.WriteLine($@"Maliat: {(hoghoogh - 100) * 0.05}$
        Hoghoogh ba kasr maliat: {hoghoogh - ((hoghoogh - 100) * 0.05)}$");

    }

    if (hoghoogh > 200)
    {
        Console.WriteLine($@"Maliat: {((hoghoogh - 200) * 0.09) + 5}$
        Hoghoogh ba kasr maliat: {hoghoogh - ((hoghoogh - 200) * 0.09) + 5}$");
    }
}
catch (FormatException)
{
    Console.WriteLine("adad vared nakardy");
}
catch (OverflowException)
{
    Console.WriteLine("adady ke vared kardy bozorg ast dobare emtehan kon");
}
finally
{
    Console.WriteLine("✅");
}