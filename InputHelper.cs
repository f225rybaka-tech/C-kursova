using System.Globalization;

namespace TransportWinForms;

public static class InputHelper
{
    public static string RequiredText(string value, string fieldName)
    {
        string text = value.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ValidationException($"Поле \"{fieldName}\" не може бути порожнім.");
        }

        return text;
    }

    public static int PositiveInt(string value, string fieldName)
    {
        string text = RequiredText(value, fieldName);
        if (!int.TryParse(text, out int number))
        {
            throw new ValidationException($"Поле \"{fieldName}\" повинно бути цілим числом.");
        }

        if (number <= 0)
        {
            throw new ValidationException($"Поле \"{fieldName}\" повинно бути більшим за 0.");
        }

        return number;
    }

    public static int NotNegativeInt(string value, string fieldName)
    {
        string text = RequiredText(value, fieldName);
        if (!int.TryParse(text, out int number))
        {
            throw new ValidationException($"Поле \"{fieldName}\" повинно бути цілим числом.");
        }

        if (number < 0)
        {
            throw new ValidationException($"Поле \"{fieldName}\" не може бути від'ємним.");
        }

        return number;
    }

    public static double PositiveDouble(string value, string fieldName)
    {
        double number = ParseDouble(value, fieldName);
        if (number <= 0)
        {
            throw new ValidationException($"Поле \"{fieldName}\" повинно бути більшим за 0.");
        }

        return number;
    }

    public static double NotNegativeDouble(string value, string fieldName)
    {
        double number = ParseDouble(value, fieldName);
        if (number < 0)
        {
            throw new ValidationException($"Поле \"{fieldName}\" не може бути від'ємним.");
        }

        return number;
    }

    public static double ParseDouble(string value, string fieldName)
    {
        string text = RequiredText(value, fieldName).Replace(',', '.');
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
        {
            throw new ValidationException($"Поле \"{fieldName}\" повинно бути числом.");
        }

        return number;
    }
}
