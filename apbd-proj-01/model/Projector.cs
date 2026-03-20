namespace apbd_proj_01.model;

public class Projector : Device
{
    private const string Type = "PRJ";
    
    private int? Resolution;
    private int? Brightness;
    private  int? Contrast;


    public Projector(string modelName) : base(Type, modelName)
    {
        this.Resolution = null;
        this.Brightness = null;
        this.Contrast = null;
    }

    public Projector(string modelName ,int? brightness, int? resolution, int? contrast) : base(Type, modelName)
    {
        this.Resolution = resolution;
        this.Brightness = brightness;
        this.Contrast = contrast;
    }
}