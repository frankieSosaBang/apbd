namespace apbd_proj_01.model;

public class Camera : Device
{
    private const string Type = "CAM";
    
    private int? Megapixels { get; set; }
    private string? VideoQuality { get; set; }
    private string? CameraType { get; set; }
    
    public Camera(string modelName,float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName , priceForDay, priceForMonth, lateFeePriceForDay)
    {
        this.CameraType = null;
        this.VideoQuality = null;
        this.Megapixels = null;
    }

    public Camera(string modelName, int? megapixels, string? videoQuality, string? cameraType, float priceForDay, float priceForMonth, float lateFeePriceForDay) : base(Type, modelName , priceForDay, priceForMonth, lateFeePriceForDay)
    {
        this.Megapixels = megapixels;
        this.VideoQuality = videoQuality;
        this.CameraType = cameraType;
    }
    
}