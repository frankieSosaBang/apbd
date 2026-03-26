using apbd_proj_01.model;

namespace apbd_proj_01.service;

public class RentalService
{
    private List<Device> Devices { get; set; }
    private List<Person> Persons { get; set; }
    private List<Rental> Rentals { get; set; }

    public RentalService()
    {
        this.Devices = new List<Device>();
        this.Persons = new List<Person>();
        this.Rentals = new List<Rental>();
    }

    public void addPerson(Person person)
    {
        Persons.Add(person);
    }

    public void addPerson(PersonType type, string name, string? lastName, string email, string? phoneNumber)
    {
        Persons.Add(new Person(type, name, lastName, email, phoneNumber));
    }

    public void removePerson(Person person)
    {
        Persons.Remove(person);
    }

    public void addDevice(Device device)
    {
        Devices.Add(device);
    }
    public void removeDevice(Device device)
    {
        Devices.Remove(device);
    }

    public void showAvalaibleDeviceStatus()
    {
        Console.WriteLine("Status wypożyczalni (dostępne): ");
        Console.WriteLine($"{"type",-16}{"id",-16}{"model name",-16}{"status",-16}");
        foreach (Device device in Devices)
        {
            if (device.availabityStatus)
            {
                Console.WriteLine(device.ToString());
            }
        }
    }

    public void showDeviceStatus()
    {
        Console.WriteLine("Status wypożyczalni");
        Console.WriteLine($"{"type",-16}{"id",-16}{"model name",-16}{"status",-16}");
        foreach (var device in Devices)
        {
            Console.WriteLine(device.ToString());
        }
    }

    public Rental? rentDevice(Device device, Person person, DateTime endTime)
    {
        if (!Policy.ableToRent(device, person))
        {
            return null;
        }

        var rental = new Rental(person, device, DateTime.Now, endTime);
        Rentals.Add(rental);
        person.Devices.Add(device);
        device.availabityStatus = false;
        return rental;
    }

    public decimal? returnDevice(Person person, Device device)
    {
        var rental = Rentals.FirstOrDefault(r => r.person == person && r.device == device && r.IsActive);
        if (rental == null)
        {
            Console.WriteLine(person + " nie ma tego urządzenia");
            return null;
        }

        person.Devices.Remove(device);
        device.availabityStatus = true;
        rental.Complete(DateTime.Now);
        return Policy.CalculateLateFee(rental, DateTime.Now);
    }

    public void raport()
    {
        Console.WriteLine($"Raport z dnia: {DateTime.Now}");
        Console.WriteLine($"Liczba użytkowników: {Persons.Count}");
        Console.WriteLine($"Liczba sprzętów: {Devices.Count}");
        Console.WriteLine($"Dostępne sprzęty: {Devices.Count(d => d.availabityStatus)}");
        Console.WriteLine($"Aktywne wypożyczenia: {Rentals.Count(r => r.IsActive)}");
        Console.WriteLine($"Przeterminowane wypożyczenia: {Rentals.Count(r => r.IsActive && r.EndDate < DateTime.Now)}");
    }

    public bool setUnavailable(Device device)
    {
        if (Rentals.Any(r => r.device == device && r.IsActive))
        {
            return false;
        }

        device.availabityStatus = false;
        return true;
    }

    public List<Rental> getActiveRentalsFor(Person person)
    {
        return Rentals.Where(r => r.person == person && r.IsActive).ToList();
    }

    public List<Rental> getOverdueRentals()
    {
        return Rentals.Where(r => r.IsActive && r.EndDate < DateTime.Now).ToList();
    }

    public List<Person> getPersons() => Persons;
    public List<Device> getDevices() => Devices;

    public Person? findPerson(string id)
    {
        return Persons.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public Device? findDevice(string id)
    {
        return Devices.FirstOrDefault(d => d.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }
}