using System.Globalization;

namespace TransportWinForms;

public class MainForm : Form
{
    private readonly Schedule schedule = new();

    private readonly ComboBox carTypeBox = new();
    private readonly TextBox numberBox = new();
    private readonly TextBox brandBox = new();
    private readonly TextBox capacityBox = new();
    private readonly TextBox fuelRateBox = new();
    private readonly TextBox basePlaceBox = new();
    private readonly Label extraLabel = new();
    private readonly TextBox extraBox = new();

    private readonly TextBox driverNameBox = new();
    private readonly TextBox tableNumberBox = new();
    private readonly TextBox salaryBox = new();

    private readonly TextBox dateBox = new();
    private readonly TextBox destinationBox = new();
    private readonly TextBox mileageBox = new();
    private readonly TextBox tonsBox = new();
    private readonly TextBox calculatedFuelBox = new();

    private readonly DataGridView flightsGrid = new();
    private readonly Label totalsLabel = new();

    public MainForm()
    {
        Text = "Розклад автомобільних перевезень";
        Width = 1180;
        Height = 760;
        MinimumSize = new Size(980, 650);
        StartPosition = FormStartPosition.CenterScreen;

        BuildInterface();
        RefreshTable();
    }

    private void BuildInterface()
    {
        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(10)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 260));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        TableLayoutPanel inputPanel = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3
        };
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));

        inputPanel.Controls.Add(BuildCarGroup(), 0, 0);
        inputPanel.Controls.Add(BuildDriverGroup(), 1, 0);
        inputPanel.Controls.Add(BuildFlightGroup(), 2, 0);

        root.Controls.Add(inputPanel, 0, 0);
        root.Controls.Add(BuildButtonsPanel(), 0, 1);
        root.Controls.Add(BuildGrid(), 0, 2);

        totalsLabel.Dock = DockStyle.Fill;
        totalsLabel.TextAlign = ContentAlignment.MiddleLeft;
        totalsLabel.Font = new Font(Font, FontStyle.Bold);
        root.Controls.Add(totalsLabel, 0, 3);

        Controls.Add(root);
    }

    private GroupBox BuildCarGroup()
    {
        GroupBox group = CreateGroup("Автомобіль");
        TableLayoutPanel panel = CreateFieldsPanel(7);

        carTypeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        carTypeBox.Items.AddRange(new object[] { "Вантажний", "Легковий" });
        carTypeBox.SelectedIndex = 0;
        carTypeBox.SelectedIndexChanged += (_, _) => UpdateExtraField();

        numberBox.PlaceholderText = "AA1234BB";
        brandBox.PlaceholderText = "Volvo FH";
        capacityBox.PlaceholderText = "20";
        fuelRateBox.PlaceholderText = "28.5";
        basePlaceBox.PlaceholderText = "Kyiv ATP";
        extraBox.PlaceholderText = "Тент";

        fuelRateBox.TextChanged += (_, _) => UpdateFuelPreview();

        AddRow(panel, 0, "Тип авто", "1 - вантажний, 2 - легковий", carTypeBox);
        AddRow(panel, 1, "Державний номер", "AA1234BB", numberBox);
        AddRow(panel, 2, "Марка", "Volvo FH", brandBox);
        AddRow(panel, 3, "Вантажопідйомність, т", "20", capacityBox);
        AddRow(panel, 4, "Норма пального, л/100 км", "28.5", fuelRateBox);
        AddRow(panel, 5, "Місце приписки", "Kyiv ATP", basePlaceBox);
        AddRow(panel, 6, "Тип кузова", "Тент", extraBox, extraLabel);

        group.Controls.Add(panel);
        return group;
    }

    private GroupBox BuildDriverGroup()
    {
        GroupBox group = CreateGroup("Водій");
        TableLayoutPanel panel = CreateFieldsPanel(3);

        driverNameBox.PlaceholderText = "Ivanenko I.I.";
        tableNumberBox.PlaceholderText = "1001";
        salaryBox.PlaceholderText = "32000";

        AddRow(panel, 0, "Прізвище та ініціали", "Ivanenko I.I.", driverNameBox);
        AddRow(panel, 1, "Табельний номер", "1001", tableNumberBox);
        AddRow(panel, 2, "Оклад", "32000", salaryBox);

        group.Controls.Add(panel);
        return group;
    }

    private GroupBox BuildFlightGroup()
    {
        GroupBox group = CreateGroup("Рейс");
        TableLayoutPanel panel = CreateFieldsPanel(5);

        dateBox.PlaceholderText = "2026-05-03";
        destinationBox.PlaceholderText = "Lviv";
        mileageBox.PlaceholderText = "540";
        tonsBox.PlaceholderText = "18";
        calculatedFuelBox.ReadOnly = true;
        calculatedFuelBox.TabStop = false;

        mileageBox.TextChanged += (_, _) => UpdateFuelPreview();

        AddRow(panel, 0, "Дата рейсу", "2026-05-03", dateBox);
        AddRow(panel, 1, "Кінцевий пункт", "Lviv", destinationBox);
        AddRow(panel, 2, "Кілометраж, км", "540", mileageBox);
        AddRow(panel, 3, "Перевезено, т", "18", tonsBox);
        AddRow(panel, 4, "Пальне за рейс, л", "рахується автоматично", calculatedFuelBox);

        group.Controls.Add(panel);
        return group;
    }

    private FlowLayoutPanel BuildButtonsPanel()
    {
        FlowLayoutPanel panel = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 8, 0, 0)
        };

        panel.Controls.Add(CreateButton("Додати рейс", AddFlightClick));
        panel.Controls.Add(CreateButton("Зчитати з файлу", LoadClick));
        panel.Controls.Add(CreateButton("Записати у файл", SaveClick));
        panel.Controls.Add(CreateButton("Видалити вибраний", DeleteClick));
        panel.Controls.Add(CreateButton("Очистити розклад", ClearScheduleClick));
        panel.Controls.Add(CreateButton("Очистити поля", (_, _) => ClearFields()));

        return panel;
    }

    private DataGridView BuildGrid()
    {
        flightsGrid.Dock = DockStyle.Fill;
        flightsGrid.ReadOnly = true;
        flightsGrid.AllowUserToAddRows = false;
        flightsGrid.AllowUserToDeleteRows = false;
        flightsGrid.MultiSelect = false;
        flightsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        flightsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        flightsGrid.RowHeadersVisible = false;

        flightsGrid.Columns.Add("Number", "#");
        flightsGrid.Columns.Add("Date", "Дата");
        flightsGrid.Columns.Add("Destination", "Пункт");
        flightsGrid.Columns.Add("Car", "Автомобіль");
        flightsGrid.Columns.Add("CarType", "Тип");
        flightsGrid.Columns.Add("Driver", "Водій");
        flightsGrid.Columns.Add("Mileage", "Км");
        flightsGrid.Columns.Add("Tons", "Тонн");
        flightsGrid.Columns.Add("Fuel", "Пальне, л");

        return flightsGrid;
    }

    private static GroupBox CreateGroup(string title)
    {
        return new GroupBox
        {
            Text = title,
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };
    }

    private static TableLayoutPanel CreateFieldsPanel(int rows)
    {
        TableLayoutPanel panel = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = rows
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

        for (int i = 0; i < rows; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
        }

        return panel;
    }

    private static void AddRow(TableLayoutPanel panel, int row, string label, string example, Control control, Label? existingLabel = null)
    {
        Label labelControl = existingLabel ?? new Label();
        labelControl.Text = $"{label}\nприклад: {example}";
        labelControl.Dock = DockStyle.Fill;
        labelControl.TextAlign = ContentAlignment.MiddleLeft;

        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(4, 7, 4, 4);

        panel.Controls.Add(labelControl, 0, row);
        panel.Controls.Add(control, 1, row);
    }

    private static Button CreateButton(string text, EventHandler click)
    {
        Button button = new()
        {
            Text = text,
            AutoSize = true,
            Height = 34,
            Margin = new Padding(0, 0, 8, 0)
        };
        button.Click += click;
        return button;
    }

    private void UpdateExtraField()
    {
        if (carTypeBox.SelectedIndex == 0)
        {
            extraLabel.Text = "Тип кузова\nприклад: Тент";
            extraBox.PlaceholderText = "Тент";
        }
        else
        {
            extraLabel.Text = "Що перевозить\nприклад: Документи";
            extraBox.PlaceholderText = "Документи";
        }
    }

    private void UpdateFuelPreview()
    {
        if (TryReadPositiveDouble(fuelRateBox.Text, out double fuelRate) &&
            TryReadPositiveDouble(mileageBox.Text, out double mileage))
        {
            double fuel = fuelRate * mileage / 100.0;
            calculatedFuelBox.Text = fuel.ToString("0.00", CultureInfo.InvariantCulture);
        }
        else
        {
            calculatedFuelBox.Text = "";
        }
    }

    private static bool TryReadPositiveDouble(string text, out double value)
    {
        text = text.Trim().Replace(',', '.');
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value > 0;
    }

    private T ReadField<T>(Control control, string fieldName, Func<T> reader)
    {
        try
        {
            return reader();
        }
        catch (ValidationException error)
        {
            MessageBox.Show(
                $"Помилка у полі \"{fieldName}\":\n{error.Message}",
                "Помилка введення",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            control.Focus();
            throw;
        }
    }

    private Automobile ReadAutomobileFromForm()
    {
        int type = ReadField(carTypeBox, "Тип авто", () => carTypeBox.SelectedIndex);
        if (type != 0 && type != 1)
        {
            throw new ValidationException("Оберіть тип авто.");
        }

        string number = ReadField(numberBox, "Державний номер", () =>
        {
            Automobile car = new();
            car.SetNumber(numberBox.Text);
            return car.Number;
        });

        string brand = ReadField(brandBox, "Марка", () =>
        {
            Automobile car = new();
            car.SetBrand(brandBox.Text);
            return car.Brand;
        });

        double capacity = ReadField(capacityBox, "Вантажопідйомність", () =>
            InputHelper.PositiveDouble(capacityBox.Text, "вантажопідйомність"));

        double fuelRate = ReadField(fuelRateBox, "Норма пального", () =>
            InputHelper.PositiveDouble(fuelRateBox.Text, "норма пального"));

        string basePlace = ReadField(basePlaceBox, "Місце приписки", () =>
            InputHelper.RequiredText(basePlaceBox.Text, "місце приписки"));

        string extra = ReadField(extraBox, type == 0 ? "Тип кузова" : "Що перевозить", () =>
            InputHelper.RequiredText(extraBox.Text, type == 0 ? "тип кузова" : "що перевозить"));

        if (type == 0)
        {
            return new Truck(number, brand, capacity, fuelRate, basePlace, extra);
        }

        return new LightCar(number, brand, capacity, fuelRate, basePlace, extra);
    }

    private Driver ReadDriverFromForm()
    {
        string name = ReadField(driverNameBox, "Прізвище та ініціали", () =>
            InputHelper.RequiredText(driverNameBox.Text, "прізвище та ініціали"));

        int tableNumber = ReadField(tableNumberBox, "Табельний номер", () =>
            InputHelper.PositiveInt(tableNumberBox.Text, "табельний номер"));

        double salary = ReadField(salaryBox, "Оклад", () =>
            InputHelper.NotNegativeDouble(salaryBox.Text, "оклад"));

        return new Driver(name, tableNumber, salary);
    }

    private Flight ReadFlightFromForm()
    {
        Automobile automobile = ReadAutomobileFromForm();
        Driver driver = ReadDriverFromForm();

        string date = ReadField(dateBox, "Дата рейсу", () =>
        {
            Flight flight = new();
            flight.SetDate(dateBox.Text);
            return flight.Date;
        });

        string destination = ReadField(destinationBox, "Кінцевий пункт", () =>
            InputHelper.RequiredText(destinationBox.Text, "кінцевий пункт"));

        double mileage = ReadField(mileageBox, "Кілометраж", () =>
            InputHelper.PositiveDouble(mileageBox.Text, "кілометраж"));

        double tons = ReadField(tonsBox, "Перевезено тонн", () =>
        {
            double value = InputHelper.NotNegativeDouble(tonsBox.Text, "перевезено тонн");
            if (value > automobile.Capacity)
            {
                throw new ValidationException("Вантаж не може перевищувати вантажопідйомність авто.");
            }

            return value;
        });

        return new Flight(automobile, driver, date, destination, mileage, tons);
    }

    private void AddFlightClick(object? sender, EventArgs e)
    {
        try
        {
            Flight flight = ReadFlightFromForm();
            schedule.AddFlight(flight);
            RefreshTable();

            MessageBox.Show(
                $"Рейс додано.\nРозраховані витрати пального: {flight.FuelUsed:0.00} л",
                "Готово",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ValidationException)
        {
        }
    }

    private void LoadClick(object? sender, EventArgs e)
    {
        try
        {
            using OpenFileDialog dialog = new()
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                FileName = "flights.txt",
                InitialDirectory = GetDefaultDataDirectory()
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                schedule.LoadFromFile(dialog.FileName);
                RefreshTable();
                MessageBox.Show("Дані зчитано з файлу.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Помилка файлу", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        try
        {
            using SaveFileDialog dialog = new()
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                FileName = "flights.txt",
                InitialDirectory = GetDefaultDataDirectory()
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                schedule.SaveToFile(dialog.FileName);
                MessageBox.Show("Дані записано у файл.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Помилка файлу", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteClick(object? sender, EventArgs e)
    {
        try
        {
            if (flightsGrid.SelectedRows.Count == 0)
            {
                throw new ValidationException("Оберіть рейс у таблиці.");
            }

            int index = (int)flightsGrid.SelectedRows[0].Tag!;
            schedule.DeleteFlight(index);
            RefreshTable();
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearScheduleClick(object? sender, EventArgs e)
    {
        schedule.Clear();
        RefreshTable();
    }

    private void ClearFields()
    {
        carTypeBox.SelectedIndex = 0;
        numberBox.Clear();
        brandBox.Clear();
        capacityBox.Clear();
        fuelRateBox.Clear();
        basePlaceBox.Clear();
        extraBox.Clear();
        driverNameBox.Clear();
        tableNumberBox.Clear();
        salaryBox.Clear();
        dateBox.Clear();
        destinationBox.Clear();
        mileageBox.Clear();
        tonsBox.Clear();
        calculatedFuelBox.Clear();
    }

    private void RefreshTable()
    {
        flightsGrid.Rows.Clear();

        for (int i = 0; i < schedule.Count; i++)
        {
            Flight flight = schedule[i];
            int rowIndex = flightsGrid.Rows.Add(
                i + 1,
                flight.Date,
                flight.Destination,
                flight.Automobile.Brand,
                flight.Automobile.TypeName,
                flight.Driver.Name,
                flight.Mileage.ToString("0.##", CultureInfo.InvariantCulture),
                flight.Tons.ToString("0.##", CultureInfo.InvariantCulture),
                flight.FuelUsed.ToString("0.00", CultureInfo.InvariantCulture));

            flightsGrid.Rows[rowIndex].Tag = i;
        }

        totalsLabel.Text =
            $"Кількість рейсів: {schedule.Count}    " +
            $"Загальний об'єм перевезень: {schedule.TotalTons():0.##} т    " +
            $"Загальні витрати пального: {schedule.TotalFuel():0.00} л";
    }

    private static string GetDefaultDataDirectory()
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "data");
        return Directory.Exists(directory) ? directory : AppContext.BaseDirectory;
    }
}
