using System;

class Player : Person
{
    private string position;
    private string teamName;
    private int goals;
    private int assists;
    private int gamesPlayed;

    public string Position
    {
        get { return position; }
        set { position = value; }
    }

    public string TeamName
    {
        get { return teamName; }
        set { teamName = value; }
    }

    public int Goals
    {
        get { return goals; }
        set { goals = value; }
    }

    public int Assists
    {
        get { return assists; }
        set { assists = value; }
    }

    public int GamesPlayed
    {
        get { return gamesPlayed; }
        set { gamesPlayed = value; }
    }

    public Player(string name, int age, string position, string teamName)
        : base(name, age)
    {
        if (age < 0)
            throw new InvalidAgeException($"Age {age} is not valid. Age cannot be negative.");

        this.position = position;
        this.teamName = teamName;
        this.goals = 0;
        this.assists = 0;
        this.gamesPlayed = 0;
    }

    public void UpdateStats(int goals, int assists)
    {
        this.goals += goals;
        this.assists += assists;
        this.gamesPlayed++;
    }

    public void UpdateStats(int goals, int assists, int gamesPlayed)
    {
        this.goals += goals;
        this.assists += assists;
        this.gamesPlayed += gamesPlayed;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Team: {teamName}, Position: {position}, Goals: {goals}, Assists: {assists}, Games Played: {gamesPlayed}");
    }
}