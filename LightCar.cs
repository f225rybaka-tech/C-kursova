namespace TransportWinForms;

public class LightCar : Automobile
{
    private string cargoType = "Документи";

    public LightCar()
    {
    }

    public LightCar(string number, string brand, double capacity, double fuelRate, string basePlace, string cargoType)
        : base(number, brand, capacity, fuelRate, basePlace)
    {
        SetCargoType(cargoType);
    }

    public LightCar(LightCar other)
        : base(other)
    {
        SetCargoType(other.CargoType);
    }

    ~LightCar()
    {
    }

    public string CargoType => cargoType;
    public override string TypeName => "Легковий";
    public override string ExtraInfo => CargoType;

    public void SetCargoType(string value)
    {
        cargoType = InputHelper.RequiredText(value, "що перевозить легковий автомобіль");
    }

    public override Automobile Clone()
    {
        return new LightCar(this);
    }

    public override string GetInfo()
    {
        return $"Легковий: {Brand}";
    }
}
