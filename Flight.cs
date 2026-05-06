using System.Globalization;

namespace TransportWinForms;

public class Flight : IDisplayable
{
    private Automobile automobile = new();
    private Driver driver = new();
    private string date = "2026-01-01";
    private string destination = "Kyiv";
    private double mileage = 1;
    private double tons;
    private double fuelUsed;

    public Flight()
    {
    }

    public Flight(Automobile automobile, Driver driver, string date, string destination, double mileage, double tons)
    {
        SetValues(automobile, driver, date, destination, mileage, tons);
    }

    public Flight(Flight other)
        : this(other.Automobile, other.Driver, other.Date, other.Destination, other.Mileage, other.Tons)
    {
    }

    ~Flight()
    {
    }

    public Automobile Automobile => automobile;
    public Driver Driver => driver;
    public string Date => date;
    public string Destination => destination;
    public double Mileage => mileage;
    public double Tons => tons;
    public double FuelUsed => fuelUsed;

    public void SetValues(Automobile automobile, Driver driver, string date, string destination, double mileage, double tons)
    {
        SetAutomobile(automobile);
        SetDriver(driver);
        SetDate(date);
        SetDestination(destination);
        SetMileage(mileage);
        SetTons(tons);
        fuelUsed = CalculateFuelUsed();
    }

    public void SetAutomobile(Automobile value)
    {
        automobile = value.Clone();
        fuelUsed = CalculateFuelUsed();
    }

    public void SetDriver(Driver value)
    {
        driver = new Driver(value);
    }

    public void SetDate(string value)
    {
        string text = InputHelper.RequiredText(value, "дата рейсу");
        if (!DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            throw new ValidationException("Дата повинна мати формат YYYY-MM-DD, наприклад 2026-05-03.");
        }

        date = text;
    }

    public void SetDestination(string value)
    {
        destination = InputHelper.RequiredText(value, "кінцевий пункт");
    }

    public void SetMileage(double value)
    {
        if (value <= 0)
        {
            throw new ValidationException("Кілометраж повинен бути більшим за 0.");
        }

        mileage = value;
        fuelUsed = CalculateFuelUsed();
    }

    public void SetTons(double value)
    {
        if (value < 0)
        {
            throw new ValidationException("Кількість тонн не може бути від'ємною.");
        }

        if (value > Automobile.Capacity)
        {
            throw new ValidationException("Перевезено більше тонн, ніж дозволяє вантажопідйомність авто.");
        }

        tons = value;
    }

    public double CalculateFuelUsed()
    {
        return Automobile.FuelRate * Mileage / 100.0;
    }

    public string GetInfo()
    {
        return Destination;
    }

    public IEnumerable<string> ToFileLines()
    {
        yield return Automobile is Truck ? "TRUCK" : "LIGHT";
        yield return Automobile.Number;
        yield return Automobile.Brand;
        yield return Automobile.Capacity.ToString(CultureInfo.InvariantCulture);
        yield return Automobile.FuelRate.ToString(CultureInfo.InvariantCulture);
        yield return Automobile.BasePlace;
        yield return Automobile.ExtraInfo;
        yield return Driver.Name;
        yield return Driver.TableNumber.ToString(CultureInfo.InvariantCulture);
        yield return Driver.Salary.ToString(CultureInfo.InvariantCulture);
        yield return Date;
        yield return Destination;
        yield return Mileage.ToString(CultureInfo.InvariantCulture);
        yield return Tons.ToString(CultureInfo.InvariantCulture);
    }
}
