string produktNavn = "Trådløst tastatur";

decimal prisUdenMoms = 799.00m;
decimal momsSats = 0.25m;

decimal momsBeløb = prisUdenMoms * momsSats;
decimal prisMedMoms = prisUdenMoms + momsBeløb;

Console.WriteLine("=====================");
Console.WriteLine("      Trådløst tastatur  ");
Console.WriteLine("=====================");
Console.WriteLine($"Produkt: {produktNavn}");
Console.WriteLine($"Pris uden moms: {prisUdenMoms:C}");
Console.WriteLine($"Moms (25%): {momsBeløb:C}");
Console.WriteLine($"Pris med moms: {prisMedMoms:C}");
Console.WriteLine("=====================");