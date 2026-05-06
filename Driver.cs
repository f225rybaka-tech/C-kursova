namespace TransportWinForms;

public class Driver : IDisplayable
{
    private string name = "No name";
    private int tableNumber = 1;
    private double salary;

    public Driver()
    {
    }

    public Driver(string name, int tableNumber, double salary)
    {
        SetValues(name, tableNumber, salary);
    }

    public Driver(Driver other)
    {
        SetValues(other.Name, other.TableNumber, other.Salary);
    }

    ~Driver()
    {
    }

    public string Name => name;
    public int TableNumber => tableNumber;
    public double Salary => salary;

    public void SetValues(string name, int tableNumber, double salary)
    {
        SetName(name);
        SetTableNumber(tableNumber);
        SetSalary(salary);
    }

    public void SetName(string value)
    {
        name = InputHelper.RequiredText(value, "прізвище та ініціали водія");
    }

    public void SetTableNumber(int value)
    {
        if (value <= 0)
        {
            throw new ValidationException("Табельний номер повинен бути більшим за 0.");
        }

        tableNumber = value;
    }

    public void SetSalary(double value)
    {
        if (value < 0)
        {
            throw new ValidationException("Оклад не може бути від'ємним.");
        }

        salary = value;
    }

    public string GetSurname()
    {
        int spaceIndex = Name.IndexOf(' ');
        return spaceIndex < 0 ? Name : Name[..spaceIndex];
    }

    public string GetInfo()
    {
        return GetSurname();
    }

    public override string ToString()
    {
        return $"{Name}, таб. № {TableNumber}";
    }
}
