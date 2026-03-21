using apbd_proj_01.model;

namespace apbd_proj_01.service;

public class Policy
{
    public static bool ableToRent(Device dev, Person per)
    {
        int num;
        if (per.Type == PersonType.Employee)
        {
            num = 2;
        }
        else
        {
            num = 5;
        }

        return(per.Devices.Count() <= num && dev.availabityStatus == true);
    }
}