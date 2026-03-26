namespace apbd_proj_01.model;

public enum RentalStatus
{
    InFuture,
    InProgress,
    Completed
}

public class Rental
{
<<<<<<< HEAD
    private RentalStatus status { get; set; }
    private Person person { get; set; }
    private Device device { get; set; }
    private DateTime startDate { get; set; }
    private DateTime endDate { get; set; }
=======
    public RentalStatus status { get; private set; }
    public Person person { get; private set; }
    public Device device { get; set; }
    public DateTime startDate { get; private set; }
    public DateTime EndDate { get; set; }
    public DateTime? ReturnDate { get; private set; }
    public bool IsActive => status == RentalStatus.InProgress;

>>>>>>> service

    public Rental(Person person, Device device, DateTime startDate, DateTime endDate)
    {
        this.person = person;
        this.device = device;
        this.startDate = startDate;
<<<<<<< HEAD
        this.endDate = endDate;
=======
        this.EndDate = endDate;
        this.status = startDate > DateTime.Now ? RentalStatus.InFuture : RentalStatus.InProgress;
    }

    public void Complete(DateTime returnDate)
    {
        ReturnDate = returnDate;
        status = RentalStatus.Completed;
>>>>>>> service
    }
}