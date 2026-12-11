namespace Lib.Tests;

public class ScoresTests
{
    [Fact]
    public void Score_B_is_1() => Assert.Equal(1, Scores.Score(Kind.B));

    [Fact]
    public void ScoreMaybe_B_is_1() => Assert.Equal(1, Scores.ScoreMaybe(Kind.B));

    [Fact]
    public void ScoreNumber_5_is_1() => Assert.Equal(1, Scores.ScoreNumber(5));

    [Fact]
    public void ScoreObject_B_is_1() => Assert.Equal(1, Scores.ScoreObject(Kind.B));
}
