namespace TransportWinForms;

public class Truck : Automobile
{
    private string bodyType = "Тент";

    public Truck()
    {
    }

    public Truck(string number, string brand, double capacity, double fuelRate, string basePlace, string bodyType)
        : base(number, brand, capacity, fuelRate, basePlace)
    {
        SetBodyType(bodyType);
    }

    public Truck(Truck other)
        : base(other)
    {
        SetBodyType(other.BodyType);
    }

    ~Truck()
    {
    }

    public string BodyType => bodyType;
    public override string TypeName => "Вантажний";
    public override string ExtraInfo => BodyType;

    public void SetBodyType(string value)
    {
        bodyType = InputHelper.RequiredText(value, "тип кузова");
    }

    public override Automobile Clone()
    {
        return new Truck(this);
    }

    public override string GetInfo()
    {
        return $"Вантажний: {Brand}";
    }
}
