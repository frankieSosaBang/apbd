using apbd_proj_01.model;
using apbd_proj_01.service;

<<<<<<< HEAD
using apbd_proj_01.model;

Console.WriteLine("Hello, World!");

Device proj1 = new Projector("hej", 0, 0, 0);
Device proj2 = new Projector("hejhej", 0, 0, 0);
Device proj3 = new Projector("dupa", 0, 0, 0);
Device proj4 = new Projector("hej", 0, 0, 0);

Console.WriteLine(proj1);
Console.WriteLine(proj2);
Console.WriteLine(proj3);
Console.WriteLine(proj4);
var osoba = new Person(PersonType.Employee,"franki", "lod", "przyklad@gmail.com", null);
var osoba1 = new Person(PersonType.Employee,"franki", "lod", "przyklad@gmail.com", null);
var osoba2 = new Person(PersonType.Studnet,"franki", "lod", "przyklad@gmail.com", null);
Console.WriteLine(osoba);
Console.WriteLine(osoba1);
Console.WriteLine(osoba2);
=======
var rs = new RentalService();
SeedData(rs);

while (true)
{
    PrintMenu();
    var op = Console.ReadLine();
    Console.WriteLine();

    switch (op)
    {
        case "1":
            AddUser(rs);
            break;
        case "2":
            AddDevice(rs);
            break;
        case "3":
            rs.showDeviceStatus();
            break;
        case "4":
            rs.showAvalaibleDeviceStatus();
            break;
        case "5":
            RentDevice(rs);
            break;
        case "6":
            ReturnDevice(rs);
            break;
        case "7":
            MarkUnavailable(rs);
            break;
        case "8":
            ShowUserActiveRentals(rs);
            break;
        case "9":
            ShowOverdueRentals(rs);
            break;
        case "10":
            rs.raport();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Nieznana opcja.");
            break;
    }

    Console.WriteLine();
}

static void PrintMenu()
{
    Console.WriteLine("=== Wypozyczalnia ===");
    Console.WriteLine("1. Dodaj użytkownika");
    Console.WriteLine("2. Dodaj sprzęt");
    Console.WriteLine("3. Lista całego sprzętu");
    Console.WriteLine("4. Lista sprzętu dostępnego");
    Console.WriteLine("5. Wypożycz sprzęt");
    Console.WriteLine("6. Zwróć sprzęt (z karą)");
    Console.WriteLine("7. Oznacz sprzęt jako niedostępny");
    Console.WriteLine("8. Aktywne wypożyczenia użytkownika");
    Console.WriteLine("9. Lista przeterminowanych wypożyczeń");
    Console.WriteLine("10. Raport");
    Console.WriteLine("0. Wyjście");
    Console.Write("Wybierz opcję: ");
}

static void AddUser(RentalService rs)
{
    Console.Write("Typ użytkownika (S - student, E - pracownik): ");
    var t = Console.ReadLine()?.Trim().ToUpperInvariant();
    var type = t == "E" ? PersonType.Employee : PersonType.Studnet;

    Console.Write("Imię: ");
    var name = Console.ReadLine() ?? "";
    Console.Write("Nazwisko: ");
    var lastName = Console.ReadLine();
    Console.Write("Email: ");
    var email = Console.ReadLine() ?? "";
    Console.Write("Telefon (opcjonalnie): ");
    var phone = Console.ReadLine();

    rs.addPerson(type, name, lastName, email, string.IsNullOrWhiteSpace(phone) ? null : phone);
    Console.WriteLine("Dodano użytkownika.");
}

static void AddDevice(RentalService rs)
{
    Console.Write("Typ sprzętu (L - laptop, C - camera, P - projector): ");
    var t = Console.ReadLine()?.Trim().ToUpperInvariant();
    Console.Write("Model: ");
    var model = Console.ReadLine() ?? "";
    Console.Write("Cena za dzień: ");
    var pDay = float.TryParse(Console.ReadLine(), out var tmpDay) ? tmpDay : 10;
    Console.Write("Cena za miesiąc: ");
    var pMonth = float.TryParse(Console.ReadLine(), out var tmpMonth) ? tmpMonth : 100;
    Console.Write("Kara za dzień opóźnienia: ");
    var late = float.TryParse(Console.ReadLine(), out var tmpLate) ? tmpLate : 20;

    Device device = t switch
    {
        "L" => new Laptop(model, pDay, pMonth, late),
        "P" => new Projector(model, pDay, pMonth, late),
        _ => new Camera(model, pDay, pMonth, late)
    };
    rs.addDevice(device);
    Console.WriteLine($"Dodano sprzęt: {device.Id}");
}

static void RentDevice(RentalService rs)
{
    PrintPersons(rs);
    Console.Write("Podaj id użytkownika: ");
    var personId = Console.ReadLine() ?? "";
    var person = rs.findPerson(personId);
    if (person == null)
    {
        Console.WriteLine("Nie znaleziono użytkownika.");
        return;
    }

    rs.showAvalaibleDeviceStatus();
    Console.Write("Podaj id sprzętu: ");
    var deviceId = Console.ReadLine() ?? "";
    var device = rs.findDevice(deviceId);
    if (device == null)
    {
        Console.WriteLine("Nie znaleziono sprzętu.");
        return;
    }

    Console.Write("Liczba dni wypożyczenia: ");
    var days = int.TryParse(Console.ReadLine(), out var d) ? d : 1;
    var rental = rs.rentDevice(device, person, DateTime.Now.AddDays(days));
    Console.WriteLine(rental == null ? "Wypożyczenie zablokowane przez reguły." : "Wypożyczono.");
}

static void ReturnDevice(RentalService rs)
{
    PrintPersons(rs);
    Console.Write("Podaj id użytkownika: ");
    var personId = Console.ReadLine() ?? "";
    var person = rs.findPerson(personId);
    if (person == null)
    {
        Console.WriteLine("Nie znaleziono użytkownika.");
        return;
    }

    Console.WriteLine("Sprzęty użytkownika:");
    foreach (var d in person.Devices)
    {
        Console.WriteLine(d);
    }

    Console.Write("Podaj id sprzętu: ");
    var deviceId = Console.ReadLine() ?? "";
    var device = rs.findDevice(deviceId);
    if (device == null)
    {
        Console.WriteLine("Nie znaleziono sprzętu.");
        return;
    }

    var fee = rs.returnDevice(person, device);
    if (fee == null)
    {
        Console.WriteLine("Nie udało się zwrócić sprzętu.");
        return;
    }

    Console.WriteLine($"Zwrot przyjęty. Kara: {fee:0.00}");
}

static void MarkUnavailable(RentalService rs)
{
    rs.showDeviceStatus();
    Console.Write("Podaj id sprzętu: ");
    var deviceId = Console.ReadLine() ?? "";
    var device = rs.findDevice(deviceId);
    if (device == null)
    {
        Console.WriteLine("Nie znaleziono sprzętu.");
        return;
    }

    var ok = rs.setUnavailable(device);
    Console.WriteLine(ok ? "Sprzęt oznaczono jako niedostępny." : "Nie można oznaczyć aktywnie wypożyczonego sprzętu.");
}

static void ShowUserActiveRentals(RentalService rs)
{
    PrintPersons(rs);
    Console.Write("Podaj id użytkownika: ");
    var personId = Console.ReadLine() ?? "";
    var person = rs.findPerson(personId);
    if (person == null)
    {
        Console.WriteLine("Nie znaleziono użytkownika.");
        return;
    }

    var rentals = rs.getActiveRentalsFor(person);
    Console.WriteLine($"Aktywne wypożyczenia: {rentals.Count}");
    foreach (var rental in rentals)
    {
        Console.WriteLine($"{rental.device.Id} | do: {rental.EndDate:g}");
    }
}

static void ShowOverdueRentals(RentalService rs)
{
    var overdue = rs.getOverdueRentals();
    Console.WriteLine($"Przeterminowane wypożyczenia: {overdue.Count}");
    foreach (var rental in overdue)
    {
        Console.WriteLine($"{rental.person.Id} | {rental.device.Id} | termin: {rental.EndDate:g}");
    }
}

static void PrintPersons(RentalService rs)
{
    Console.WriteLine("Użytkownicy:");
    foreach (var p in rs.getPersons())
    {
        Console.WriteLine(p);
    }
}

static void SeedData(RentalService rs)
{
    rs.addDevice(new Projector("XYZ-1", 10, 200, 25));
    rs.addDevice(new Laptop("lenovo_111", 20, 350, 40));
    rs.addDevice(new Camera("nikon", 15, 250, 30));
    rs.addPerson(new Person(PersonType.Studnet, "frankie", "lod", "fralod@gmail.com", null));
    rs.addPerson(new Person(PersonType.Employee, "jan", "kow", "jankowd@gmail.com", null));
}
>>>>>>> service
