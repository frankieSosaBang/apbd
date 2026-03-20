namespace apbd_proj_01.model;

public class Laptop : Device
{
    private const string Type = "LAP";

    private string? Cpu { get; set; }
    private string? Gpu { get; set; }
    private string? Ram { get; set; }

    Laptop(string modelName) : base(Type, modelName)
    {
        this.Cpu = null;
        this.Gpu = null;
        this.Ram = null;
    }

    Laptop(string modelName, string? cpu, string? gpu, string? ram) : base(Type, modelName)
    {
        this.Cpu = cpu;
        this.Gpu = gpu;
        this.Ram = ram;
    }
    
}