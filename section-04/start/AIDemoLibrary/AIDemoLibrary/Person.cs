namespace AIDemoLibrary;

public class Person
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTimeOffset? BirthDate { get; set; }       

    public string Title { get; set; } 

    public Person() { }

    // Generate a constructor that takes first name, last name, birth date and title as parameters
    public Person(string firstName, string lastName, DateTimeOffset? birthDate, string title)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Title = title;
    }


}
