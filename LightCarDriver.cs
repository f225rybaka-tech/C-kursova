namespace TransportWinForms;

public class LightCarDriver : IDisplayable
{
    public LightCar LightCar { get; private set; }
    public Driver Driver { get; private set; }

    public LightCarDriver()
    {
        LightCar = new LightCar();
        Driver = new Driver();
    }

    public LightCarDriver(LightCar lightCar, Driver driver)
    {
        LightCar = new LightCar(lightCar);
        Driver = new Driver(driver);
    }

    public LightCarDriver(LightCarDriver other)
        : this(other.LightCar, other.Driver)
    {
    }

    ~LightCarDriver()
    {
    }

    public string GetInfo()
    {
        return $"{LightCar.Brand} / {Driver.GetSurname()}";
    }
}
