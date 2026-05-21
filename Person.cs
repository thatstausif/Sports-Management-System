class Person
{
    private string name;
    private int age;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }
}