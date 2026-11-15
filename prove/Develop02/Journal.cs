using System.IO;
public class Journal
{
    public List <Entry> _entries = new List<Entry>();

    public Journal()
    {
        
    }
    public void AddEntry(Entry newEntry)
    {
        _entries.Add(newEntry);
    }
    public void Display()
    {
        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }
    public void Save(string filename)
    {

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Entry entry in _entries)
            {
                outputFile.WriteLine(entry.FileEntry());
            }
            
        }
    }
    public void Load(string filename)
    {
        string[] lines = System.IO.File.ReadAllLines(filename);

        foreach (string line in lines)
        {    
        string[] parts = line.Split("|");
            
            Entry loadedEntry = new Entry();
            loadedEntry._date = DateTime.Parse(parts[0]);
            loadedEntry._givenPrompt = parts[1];
            loadedEntry._userEntry = parts[2];

            _entries.Add(loadedEntry);  
        }
    }
    public void Quit()
    {
        
    }
}