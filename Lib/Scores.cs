namespace Lib;

public enum Kind { A, B }

public static class Scores
{
    public static int Score(Kind kind) => kind is Kind.A ? 2 : 1;

    public static int ScoreMaybe(Kind? kind) => kind is Kind.A ? 2 : 1;

    public static int ScoreNumber(int? n) => n is 1 ? 2 : 1;

    public static int ScoreObject(object o) => o is Kind.A ? 2 : 1;
}
