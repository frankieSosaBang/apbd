namespace apbd_proj_01.model;

public class Laptop : Device
{
    private const string Type = "LAP";

    private string? Cpu { get; set; }
    private string? Gpu { get; set; }
    private string? Ram { get; set; }

<<<<<<< HEAD
    Laptop(string modelName, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName,  priceForDay, priceForMonth, lateFeePriceForDay) 
=======
    public Laptop(string modelName, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName,  priceForDay, priceForMonth, lateFeePriceForDay) 
>>>>>>> service
    {
        this.Cpu = null;
        this.Gpu = null;
        this.Ram = null;
    }

<<<<<<< HEAD
    Laptop(string modelName, string? cpu, string? gpu, string? ram, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName, priceForDay, priceForMonth, lateFeePriceForDay)
=======
    public Laptop(string modelName, string? cpu, string? gpu, string? ram, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName, priceForDay, priceForMonth, lateFeePriceForDay)
>>>>>>> service
    {
        this.Cpu = cpu;
        this.Gpu = gpu;
        this.Ram = ram;
    }
    
}