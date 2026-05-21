using System;
class Coach : Person
{
    private string teamName;
    private int experience;

    public string TeamName
    {
        get { return teamName; }
        set { teamName = value; }
    }

    public string Team
    {
        get { return teamName; }
        set { teamName = value; }
    }

    public int Experience
    {
        get { return experience; }
        set { experience = value; }
    }

    public Coach(string name, int age, string teamName, int experience)
        : base(name, age)
    {
        this.teamName = teamName;
        this.experience = experience;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Team: {teamName}, Experience: {experience} years");
    }
}