public class Menu
{
    private List<string> _menuOptions = new List<string>
    {
        "Start breathing activity",
        "Start reflecting activity",
        "Start listing activity",
        "Quit"
    };
    public void DisplayMenu()
    {
        for (int i = 0; i < _menuOptions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_menuOptions[i]}");
        }
    }
}