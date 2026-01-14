namespace BankingApplication;

public abstract class Person
{
    protected string First_name { get; set; }
    protected string Last_name { get; set; }

    public string GetFirstName()
    {
        return First_name;
    }
    public string GetLastName()
    {
        return Last_name;
    }

    protected Person(string first_name, string last_name)
    {
        First_name = first_name;
        Last_name = last_name;
    }

    public abstract void GetInfo();
}