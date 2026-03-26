namespace apbd_proj_01.model;

public class Projector : Device
{
    private const string Type = "PRJ";
    
    private int? Resolution;
    private int? Brightness;
    private  int? Contrast;


    public Projector(string modelName, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName,  priceForDay, priceForMonth, lateFeePriceForDay)
    {
        this.Resolution = null;
        this.Brightness = null;
        this.Contrast = null;
    }

    public Projector(string modelName ,int? brightness, int? resolution, int? contrast,float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName, priceForDay, priceForMonth, lateFeePriceForDay)
    {
        this.Resolution = resolution;
        this.Brightness = brightness;
        this.Contrast = contrast;
    }
}