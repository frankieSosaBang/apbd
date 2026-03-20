namespace apbd_proj_01.model;

public abstract class Device
{
    //licznik
    private static Dictionary<String, int> counter =  new Dictionary<String, int>();
    public static Dictionary<String, int> Counter { get; set; }
    
    private readonly DeviceIdentifer id;
    private bool availabityStatus { get; set; }
    private string ModelName { get; set; }
    
    public Device(string type, string modelName)
    {
        this.ModelName = modelName;
        availabityStatus = true;
        if (!counter.ContainsKey(type))
        {
            counter[type] = 0;
        }

        this.id = new DeviceIdentifer(type, counter[type]);
        counter[type]++;
    }
    

    public override string ToString()
    {
        return id.ToString();
    }
}