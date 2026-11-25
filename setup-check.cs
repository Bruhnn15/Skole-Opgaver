Console.WriteLine("C# setup check");
Console.WriteLine($"Operativsystem: {Environment.OSVersion}");
Console.WriteLine($"Computernavn: {Environment.MachineName}");
Console.WriteLine($".NET-version: {Environment.Version}");
Console.WriteLine($"Dato og tid: {DateTime.Now:dddd, dd. MMMM yyyy HH:mm}");
Console.WriteLine($"Bruger: {Environment.UserName}");
Console.WriteLine($"Language: {System.Globalization.CultureInfo.CurrentCulture.DisplayName}");
