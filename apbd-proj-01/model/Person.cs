namespace apbd_proj_01.model;

public class Person
{
    private static int _counter = 0; 
    
    private static int Counter
    {
        get 
        { 
            _counter++; 
            return _counter; 
        }
    }
    
<<<<<<< HEAD
    private string Name { get; set; }
    private string? LastName { get; set; }
    private string Email { get; set; }
    private string? PhoneNumber { get; set; }
    private string Id { get; set; }
    PersonType Type { get; set; }
    
    public Person(PersonType type, string name, string? lastName, string email, string? phoneNumber)
    {
=======
    public string Name { get; private set; }
    public string? LastName { get; private set; }
    public string Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    public string Id { get; private set; }
    public PersonType Type { get; set; }
    public List<Device> Devices { get; set; }
    
    public Person(PersonType type, string name, string? lastName, string email, string? phoneNumber)
    {
        this.Devices = new List<Device>();
>>>>>>> service
        this.Type =  type;
        this.Name = name;
        this.LastName = lastName;
        this.Email = email;
        Id = type switch
        {
            PersonType.Studnet => "S" + Counter.ToString(),
            PersonType.Employee => "E" + Counter.ToString(),
            PersonType.Engineer => "N" + Counter.ToString(),
            _ => "X" // default case
        };
        this.PhoneNumber = phoneNumber;
    }
    
    public override string ToString()
    {
        return Id + " | " + Name +  " | " + LastName + " | " + Email;
    }
}