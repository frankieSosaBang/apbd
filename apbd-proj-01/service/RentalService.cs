using System.Diagnostics.CodeAnalysis;
using apbd_proj_01.model;

namespace apbd_proj_01.service;

public class RentalService
{
    private HashSet<Device> Devices{ get; set; }
    private HashSet<Person> Persons{ get; set; }
    private HashSet<Rental> Rentals{ get; set; }

    public RentalService()
    {
        this.Devices = new HashSet<Device>();
        this.Persons = new HashSet<Person>();
        this.Rentals = new HashSet<Rental>();
    }
    
    public void addPerson(Person person) {
        Persons.Add(person);
    }
    public void addPerson(PersonType type, string name, string? lastName, string email, string? phoneNumber)
    {
        Persons.Add(new Person(type, name, lastName, email, phoneNumber));
    }
    public void removePerson(Person person) {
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

    public void addRental(Person person, Device device, DateTime startDate, DateTime endDate)
    {
        Rentals.Add(new Rental(person, device, startDate, endDate));
    }
    public void removeRental(Rental rental)
    {
        Rentals.Remove(rental);
    }

    public void showAvalaibleDeviceStatus()
    {
        Console.WriteLine("Status wyporzyczalni: ");
        Console.WriteLine($"{"type",-16}{"id", -16}{"model name", -16}{"status", -16}");
        foreach (Device device in Devices)
        {
            if (device.availabityStatus == true)
            {
                Console.WriteLine(device.ToString());    
            }
        }
    }
    public void showDeviceStatus()
    {
        Console.WriteLine("Status wyporzyczalni");
        Console.WriteLine($"{"type",-16}{"id", -16}{"model name", -16}{"status", -16}");
        foreach (var device in Devices)
        {
            Console.WriteLine(device.ToString());
        }
    }

    public Rental? rentDevice(Device device, Person person, DateTime endTime)
    {
        if (Policy.ableToRent(device, person))
        {
            var rental = new Rental(person, device,  DateTime.Now, endTime);
            return rental;
        }
        else
        {
            return null;
        }
    }

    public Rental? returnDevice(Person person, Device device)
    {
        if (person.Devices.Contains(device))
        {
            person.Devices.Remove(device);
            
        }
        else
        {
            Console.WriteLine(person.ToString() + "nie ma tego urzadzenia");
            return null;
        }
        return null;
        
    }

    public float calculateDebt(Rental rental)
    {
        if (DateTime.Now > rental.EndDate)
        {
            return ((DateTime.Now - rental.EndDate).Days * rental.device.priceForDay);
        }
        else return 0.0f;
    }

    public void raport()
    {
        Console.WriteLine($"Raport z dnia: {DateTime.Now}");
    }
}   