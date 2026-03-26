namespace apbd_proj_01.model;

public class DeviceIdentifer
{
    private string _type;
    private int _numId;
    
    public DeviceIdentifer(string type, int  numId)
    {
        this._type = type;
        this._numId = numId;
    }

    override public string ToString()
    {
        return  $"{_type}{_numId}";
    }
}