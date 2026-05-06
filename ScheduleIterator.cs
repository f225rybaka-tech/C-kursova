namespace TransportWinForms;

public class ScheduleIterator
{
    private readonly Schedule schedule;
    private int index;

    public ScheduleIterator(Schedule schedule)
    {
        this.schedule = schedule;
    }

    public bool HasNext()
    {
        return index < schedule.Count;
    }

    public Flight Next()
    {
        if (!HasNext())
        {
            throw new ValidationException("Ітератор вийшов за межі масиву рейсів.");
        }

        return schedule[index++];
    }
}
