

using apbd_proj_01.model;

Console.WriteLine("Hello, World!");

Device proj1 = new Projector("hej");
Device proj2 = new Projector("hejhej");
Device proj3 = new Projector("dupa");
Device proj4 = new Projector("hej");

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