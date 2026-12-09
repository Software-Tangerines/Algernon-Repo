// Loses the level the frame the countdown reaches 0.0s.
public class TimedSurvivalRule : LevelRule
{
    public override RuleVerdict Evaluate(SessionSnapshot snapshot)
    {
        if (snapshot.RemainingTime <= 0f)
        {
            return RuleVerdict.Lose;
        }
        return RuleVerdict.InProgress;
    }
}