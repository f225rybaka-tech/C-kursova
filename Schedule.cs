using System.Globalization;

namespace TransportWinForms;

public class Schedule
{
    private readonly List<Flight> flights = new();

    public Schedule()
    {
    }

    public Schedule(Schedule other)
    {
        foreach (Flight flight in other.flights)
        {
            AddFlight(flight);
        }
    }

    ~Schedule()
    {
    }

    public int Count => flights.Count;
    public Flight this[int index] => flights[index];
    public IReadOnlyList<Flight> Flights => flights;

    public void AddFlight(Flight flight)
    {
        flights.Add(new Flight(flight));
    }

    public void DeleteFlight(int index)
    {
        if (index < 0 || index >= flights.Count)
        {
            throw new ValidationException("Немає рейсу з таким номером.");
        }

        flights.RemoveAt(index);
    }

    public void Clear()
    {
        flights.Clear();
    }

    public double TotalTons()
    {
        double sum = 0;
        ScheduleIterator iterator = GetIterator();
        while (iterator.HasNext())
        {
            sum += iterator.Next().Tons;
        }

        return sum;
    }

    public double TotalFuel()
    {
        double sum = 0;
        ScheduleIterator iterator = GetIterator();
        while (iterator.HasNext())
        {
            sum += iterator.Next().FuelUsed;
        }

        return sum;
    }

    public ScheduleIterator GetIterator()
    {
        return new ScheduleIterator(this);
    }

    public void SaveToFile(string fileName)
    {
        List<string> lines = new() { flights.Count.ToString(CultureInfo.InvariantCulture) };
        foreach (Flight flight in flights)
        {
            lines.AddRange(flight.ToFileLines());
        }

        File.WriteAllLines(fileName, lines);
    }

    public void LoadFromFile(string fileName)
    {
        string[] lines = File.ReadAllLines(fileName);
        int index = 0;

        string ReadLine(string fieldName)
        {
            if (index >= lines.Length)
            {
                throw new ValidationException($"У файлі не вистачає поля: {fieldName}.");
            }

            string value = lines[index++].Trim();
            if (value.Length == 0)
            {
                throw new ValidationException($"Порожнє поле у файлі: {fieldName}.");
            }

            return value;
        }

        int count = InputHelper.NotNegativeInt(ReadLine("кількість рейсів"), "кількість рейсів");
        List<Flight> loaded = new();

        for (int i = 0; i < count; i++)
        {
            string type = ReadLine("тип авто").ToUpperInvariant();
            string number = ReadLine("державний номер");
            string brand = ReadLine("марка");
            double capacity = InputHelper.PositiveDouble(ReadLine("вантажопідйомність"), "вантажопідйомність");
            double fuelRate = InputHelper.PositiveDouble(ReadLine("норма пального"), "норма пального");
            string basePlace = ReadLine("місце приписки");
            string extra = ReadLine("додаткове поле авто");

            Automobile automobile = type switch
            {
                "TRUCK" => new Truck(number, brand, capacity, fuelRate, basePlace, extra),
                "LIGHT" => new LightCar(number, brand, capacity, fuelRate, basePlace, extra),
                _ => throw new ValidationException("Тип авто у файлі повинен бути TRUCK або LIGHT.")
            };

            string driverName = ReadLine("ПІБ водія");
            int tableNumber = InputHelper.PositiveInt(ReadLine("табельний номер"), "табельний номер");
            double salary = InputHelper.NotNegativeDouble(ReadLine("оклад"), "оклад");
            Driver driver = new(driverName, tableNumber, salary);

            string date = ReadLine("дата");
            string destination = ReadLine("кінцевий пункт");
            double mileage = InputHelper.PositiveDouble(ReadLine("кілометраж"), "кілометраж");
            double tons = InputHelper.NotNegativeDouble(ReadLine("перевезено тонн"), "перевезено тонн");

            loaded.Add(new Flight(automobile, driver, date, destination, mileage, tons));
        }

        flights.Clear();
        flights.AddRange(loaded);
    }
}
