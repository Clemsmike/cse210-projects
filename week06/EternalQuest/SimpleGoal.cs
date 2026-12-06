public class SimpleGoal : Goal
{
    private bool _isComplete;

    // Constructor for creating a new goal.
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    // Constructor for restoring a saved goal.
    public SimpleGoal(string name, string description, int points,
        bool isComplete)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }

        return 0;
    }

    public override string GetDetailsString()
    {
        return $"SimpleGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }

    public override string GetStatus()
    {
        return _isComplete ? "[X]" : "[ ]";
    }
}