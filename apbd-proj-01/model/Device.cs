namespace apbd_proj_01.model;

public abstract class Device
{
    //licznik
    private static Dictionary<String, int> counter =  new Dictionary<String, int>();
    public static Dictionary<String, int> Counter { get; set; }
    
    private readonly DeviceIdentifer id;
    private bool availabityStatus { get; set; }
    private string ModelName { get; set; }
    private float priceForDay { get; set; }
    private float priceForMonth {get; set; }
    private float lateFeePriceForDay { get; set; }

    public Device(string type, string modelName,  float priceForDay, float priceForMonth, float lateFeePriceForDay)
    {
        
        this.ModelName = modelName;
        this.priceForDay = priceForDay;
        this.priceForMonth = priceForMonth;
        this.lateFeePriceForDay = lateFeePriceForDay;
        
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