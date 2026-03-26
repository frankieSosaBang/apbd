namespace apbd_proj_01.model;

public abstract class Device
{
<<<<<<< HEAD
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
        
=======
    private static Dictionary<string, int> counter = new Dictionary<string, int>();
    public static Dictionary<string, int> Counter => counter;

    private string type { get; set; }
    private readonly DeviceIdentifer id;
    public bool availabityStatus { get; set; }
    public string ModelName { get; private set; }
    public float priceForDay { get; set; }
    private float priceForMonth { get; set; }
    public float lateFeePriceForDay { get; private set; }
    public string Id => id.ToString();

    public Device(string type, string modelName,  float priceForDay, float priceForMonth, float lateFeePriceForDay)
    {
        this.type = type;
>>>>>>> service
        this.ModelName = modelName;
        this.priceForDay = priceForDay;
        this.priceForMonth = priceForMonth;
        this.lateFeePriceForDay = lateFeePriceForDay;
<<<<<<< HEAD
        
=======
>>>>>>> service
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
<<<<<<< HEAD
        return id.ToString();
=======
        return $"{type,-16} | {id,-16} | {ModelName,-16} | {(availabityStatus ? "A" : "NA"),-16}";
>>>>>>> service
    }
}