using apbd_proj_01.model;

namespace apbd_proj_01.service;

public class Policy
{
    public const int StudentActiveRentalsLimit = 2;
    public const int EmployeeActiveRentalsLimit = 5;

    public static int GetLimit(PersonType personType)
    {
        return personType switch
        {
            PersonType.Studnet => StudentActiveRentalsLimit,
            PersonType.Employee => EmployeeActiveRentalsLimit,
            _ => EmployeeActiveRentalsLimit
        };
    }

    public static bool ableToRent(Device dev, Person per)
    {
        var limit = GetLimit(per.Type);
        return per.Devices.Count < limit && dev.availabityStatus;
    }

    public static decimal CalculateLateFee(Rental rental, DateTime returnDate)
    {
        if (returnDate <= rental.EndDate)
        {
            return 0m;
        }

        var lateDays = (returnDate.Date - rental.EndDate.Date).Days;
        return lateDays * (decimal)rental.device.lateFeePriceForDay;
    }
}