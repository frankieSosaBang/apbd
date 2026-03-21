namespace apbd_proj_01.model;

public enum RentalStatus
{
    InFuture,
    InProgress,
    Completed
}

public class Rental
{
    private RentalStatus status { get; set; }
    private Person person { get; set; }
    public Device device { get; set; }
    private DateTime startDate { get; set; }
    public DateTime EndDate { get; set; }


    public Rental(Person person, Device device, DateTime startDate, DateTime endDate)
    {
        this.person = person;
        this.device = device;
        this.startDate = startDate;
        this.EndDate = endDate;
    }
}