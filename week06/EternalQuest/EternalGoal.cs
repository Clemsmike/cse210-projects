public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        // Eternal goals can be recorded repeatedly.
        // Each successful recording awards points.
        return GetPoints();
    }

    public override string GetDetailsString()
    {
        return $"EternalGoal|{GetName()}|{GetDescription()}|{GetPoints()}";
    }

    public override string GetStatus()
    {
        return "[ ]";
    }
}