public class Entry
{
    public string _userEntry;
    public DateTime _date = DateTime.Now;
    public string _givenPrompt;

    public void Display()
    {
        string _fullEntry = $"{_date.ToString("MM/dd/yyyy")} - Prompt: {_givenPrompt} \n{_userEntry}\n";
        Console.WriteLine(_fullEntry);
    }

    public string FileEntry()
    {
        return $"{_date.ToString("MM/dd/yyyy")}|{_givenPrompt}|{_userEntry}";
    }
}public override string FileEntry()
    {
        return $"{_title}|{_description}|{_points}";
    }