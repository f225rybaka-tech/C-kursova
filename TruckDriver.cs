namespace TransportWinForms;

public class TruckDriver : IDisplayable
{
    public Truck Truck { get; private set; }
    public Driver Driver { get; private set; }

    public TruckDriver()
    {
        Truck = new Truck();
        Driver = new Driver();
    }

    public TruckDriver(Truck truck, Driver driver)
    {
        Truck = new Truck(truck);
        Driver = new Driver(driver);
    }

    public TruckDriver(TruckDriver other)
        : this(other.Truck, other.Driver)
    {
    }

    ~TruckDriver()
    {
    }

    public string GetInfo()
    {
        return $"{Truck.Brand} / {Driver.GetSurname()}";
    }
}
