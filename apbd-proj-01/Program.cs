

using apbd_proj_01.model;
using apbd_proj_01.service;

Console.WriteLine("Hello, World!");

Device proj1 = new Projector("XXX", 0, 0, 0);
Device proj2 = new Projector("XYZ-1", 0, 0, 0);
Device proj3 = new Projector("ABC-400y", 0, 0, 0);

Device lapt1 = new Laptop("lenovo_111", 0, 0, 0);
Device lapt2 = new Laptop("lap-123", 0, 0, 0);
Device lapt3 = new Laptop("Lap3-xyz", 0, 0, 0);

Device cam1 = new Camera("nikon", 0, 0, 0);
Device cam2 = new Camera("pocketcinema-black", 0, 0, 0);
Device cam3 = new Camera("goporo_10", 0, 0, 0);

RentalService rs = new RentalService();

rs.addDevice(proj1);
rs.addDevice(proj2);
rs.addDevice(lapt1);
rs.addDevice(lapt2);
rs.addDevice(lapt3);
rs.addDevice(cam1);
rs.addDevice(cam2);
rs.addDevice(cam3);

rs.addPerson(new Person(PersonType.Studnet, "frankie", "lod", "fralod@gmail.com", null));
rs.addPerson(new Person(PersonType.Employee, "jan", "kow", "jankowd@gmail.com", null));
rs.addPerson(new Person(PersonType.Studnet, "ola", "makot", "olamakot@gmail.com", null));
while (Console.ReadKey().Key != ConsoleKey.Escape)
{
    if (Console.ReadKey().Key == ConsoleKey.A)
    {
        if (Console.ReadKey().Key == ConsoleKey.E)
        {
            
        } else if (Console.ReadKey().Key == ConsoleKey.S)
        {
            
        } else if (Console.ReadKey().Key == ConsoleKey.D)
        {
            
        }
        else
        {
            Console.WriteLine("nie znana operacja\nS - student\nE - pracownik\nD - sprzet");
        }
        
    } else if (Console.ReadKey().Key == ConsoleKey.R)
    {
        if (Console.ReadKey().Key == ConsoleKey.E)
        {
            
        } else if (Console.ReadKey().Key == ConsoleKey.S)
        {
            
        } else if (Console.ReadKey().Key == ConsoleKey.D)
        {
            
        }
        else
        {
            Console.WriteLine("nie znana operacja\nS - student\nE - pracownik\nD - sprzet");
        }
    }
}
    


