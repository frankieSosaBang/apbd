namespace apbd_proj_01.model;

public enum RentalStatus
{
    InFuture,
    InProgress,
    Completed
}

public class Rental
{
    public RentalStatus status { get; private set; }
    public Person person { get; private set; }
    public Device device { get; set; }
    public DateTime startDate { get; private set; }
    public DateTime EndDate { get; set; }
    public DateTime? ReturnDate { get; private set; }
    public bool IsActive => status == RentalStatus.InProgress;


    public Rental(Person person, Device device, DateTime startDate, DateTime endDate)
    {
        this.person = person;
        this.device = device;
        this.startDate = startDate;
        this.EndDate = endDate;
        this.status = startDate > DateTime.Now ? RentalStatus.InFuture : RentalStatus.InProgress;
    }

    public void Complete(DateTime returnDate)
    {
        ReturnDate = returnDate;
        status = RentalStatus.Completed;
    }
}