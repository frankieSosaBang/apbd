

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