public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _completedCount;
    private int _bonus;

    // Constructor for creating a new checklist goal.
    public ChecklistGoal(string name, string description, int points,
        int targetCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _completedCount = 0;
        _bonus = bonus;
    }

    // Constructor for restoring a saved checklist goal.
    public ChecklistGoal(string name, string description, int points,
        int targetCount, int completedCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _completedCount = completedCount;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (_completedCount < _targetCount)
        {
            _completedCount++;

            if (_completedCount == _targetCount)
            {
                return GetPoints() + _bonus;
            }

            return GetPoints();
        }

        return 0;
    }

    public override string GetDetailsString()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_targetCount}|{_completedCount}|{_bonus}";
    }

    public override string GetStatus()
    {
        return _completedCount >= _targetCount
            ? "[X]"
            : $"[ ] Completed {_completedCount}/{_targetCount} times";
    }
}