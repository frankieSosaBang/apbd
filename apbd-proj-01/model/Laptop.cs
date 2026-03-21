namespace apbd_proj_01.model;

public class Laptop : Device
{
    private const string Type = "LAP";

    private string? Cpu { get; set; }
    private string? Gpu { get; set; }
    private string? Ram { get; set; }

    public Laptop(string modelName, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName,  priceForDay, priceForMonth, lateFeePriceForDay) 
    {
        this.Cpu = null;
        this.Gpu = null;
        this.Ram = null;
    }

    public Laptop(string modelName, string? cpu, string? gpu, string? ram, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName, priceForDay, priceForMonth, lateFeePriceForDay)
    {
        this.Cpu = cpu;
        this.Gpu = gpu;
        this.Ram = ram;
    }
    
}