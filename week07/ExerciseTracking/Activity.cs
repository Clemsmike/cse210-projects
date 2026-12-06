
using System;

public abstract class Activity
{
    // Private fields demonstrate encapsulation.
    private DateTime _date;
    private int _minutes;

    // Constructor.
    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    // Return the activity date.
    public DateTime GetDate()
    {
        return _date;
    }

    // Return the activity duration.
    public int GetMinutes()
    {
        return _minutes;
    }

    // Abstract methods to be implemented by derived classes.
    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    // Generate a summary of the activity.
    public virtual string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetType().Name} ({_minutes} min): " +
               $"Distance {GetDistance():0.0} km, " +
               $"Speed: {GetSpeed():0.0} kph, " +
               $"Pace: {GetPace():0.00} min per km";
    }
}