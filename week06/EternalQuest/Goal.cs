
using System;

public abstract class Goal
{
    // Private fields demonstrate encapsulation.
    private string _name;
    private string _description;
    private int _points;

    // Constructor
    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    // Public properties provide controlled access.
    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Derived classes must implement these methods.
    public abstract int RecordEvent();

    public abstract string GetDetailsString();

    public abstract string GetStatus();
}