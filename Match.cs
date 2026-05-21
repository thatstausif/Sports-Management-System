using System;
class Match
{
    private string homeTeam;
    private string awayTeam;
    private string date;
    private string venue;
    private int homeScore;
    private int awayScore;
    private bool isCompleted;

    public string HomeTeam{ get { return homeTeam; } }
    public string AwayTeam { get { return awayTeam; } }

    public string Date
    {
        get { return date; }
        set { date = value; }
    }

    public string Venue
    {
        get { return venue; }
        set { venue = value; }
    }

    public int HomeScore
    {
        get { return homeScore; }
        set { homeScore = value; }
    }

    public int AwayScore
    {
        get { return awayScore; }
        set { awayScore = value; }
    }

    public bool IsCompleted
    {
        get { return isCompleted; }
        set { isCompleted = value; }
    }

    public Match(string homeTeam, string awayTeam, string date, string venue)
    {
        this.homeTeam = homeTeam;
        this.awayTeam = awayTeam;
        this.date = date;
        this.venue = venue;
        this.homeScore = 0;
        this.awayScore = 0;
        this.isCompleted = false;
    }

    public void ShowInfo()
    {
        string score = isCompleted ? $"{homeScore} - {awayScore}" : "vs";
        string status = isCompleted ? "Completed" : "Scheduled";
        Console.WriteLine($"{homeTeam} {score} {awayTeam} on {date} at {venue} - {status}");
    }
}