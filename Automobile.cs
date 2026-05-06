using System.Text.RegularExpressions;

namespace TransportWinForms;

public class Automobile : IDisplayable
{
    private static readonly Regex CarNumberRegex = new("^[A-Z]{2}[0-9]{4}[A-Z]{2}$");

    private string number = "AA0000AA";
    private string brand = "Unknown";
    private double capacity = 1;
    private double fuelRate = 1;
    private string basePlace = "Unknown";

    public Automobile()
    {
    }

    public Automobile(string number, string brand, double capacity, double fuelRate, string basePlace)
    {
        SetValues(number, brand, capacity, fuelRate, basePlace);
    }

    public Automobile(Automobile other)
    {
        SetValues(other.Number, other.Brand, other.Capacity, other.FuelRate, other.BasePlace);
    }

    ~Automobile()
    {
    }

    public string Number => number;
    public string Brand => brand;
    public double Capacity => capacity;
    public double FuelRate => fuelRate;
    public string BasePlace => basePlace;
    public virtual string TypeName => "Автомобіль";
    public virtual string ExtraInfo => "";

    public void SetValues(string number, string brand, double capacity, double fuelRate, string basePlace)
    {
        SetNumber(number);
        SetBrand(brand);
        SetCapacity(capacity);
        SetFuelRate(fuelRate);
        SetBasePlace(basePlace);
    }

    public void SetNumber(string value)
    {
        string text = InputHelper.RequiredText(value, "державний номер").ToUpperInvariant();
        if (!CarNumberRegex.IsMatch(text))
        {
            throw new ValidationException("Номер авто повинен мати формат AA1234BB: 2 латинські літери, 4 цифри, 2 латинські літери.");
        }

        number = text;
    }

    public void SetBrand(string value)
    {
        brand = InputHelper.RequiredText(value, "марка автомобіля");
    }

    public void SetCapacity(double value)
    {
        if (value <= 0)
        {
            throw new ValidationException("Вантажопідйомність повинна бути більшою за 0.");
        }

        capacity = value;
    }

    public void SetFuelRate(double value)
    {
        if (value <= 0)
        {
            throw new ValidationException("Норма пального повинна бути більшою за 0.");
        }

        fuelRate = value;
    }

    public void SetBasePlace(string value)
    {
        basePlace = InputHelper.RequiredText(value, "місце приписки");
    }

    public virtual Automobile Clone()
    {
        return new Automobile(this);
    }

    public virtual string GetInfo()
    {
        return Brand;
    }

    public override string ToString()
    {
        return $"{Brand} [{Number}]";
    }
}
