namespace apbd_proj_01.model;

public abstract class Device
{
    //licznik
    private static Dictionary<String, int> counter =  new Dictionary<String, int>();
    public static Dictionary<String, int> Counter { get; set; }

    private string type { get; set; }
    private readonly DeviceIdentifer id;
    public bool availabityStatus { get; set; }
    private string ModelName { get; set; }
    public float priceForDay { get; set; }
    private float priceForMonth {get; set; }
    private float lateFeePriceForDay { get; set; }

    public Device(string type, string modelName,  float priceForDay, float priceForMonth, float lateFeePriceForDay)
    {
        this.type = type;
        this.ModelName = modelName;
        this.priceForDay = priceForDay;
        this.priceForMonth = priceForMonth;
        this.lateFeePriceForDay = lateFeePriceForDay;
        this.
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
        return $"{type,-16} | {id,-16} | {ModelName,-16} | {(availabityStatus ? "A" : "NA"),-16}";
    }
}