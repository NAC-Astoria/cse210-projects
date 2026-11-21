public class Scripture
{

    private Reference _reference;
    private List<Word> _words;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();

        string[] singleWords = text.Split();
        foreach ( string singleWord in singleWords)
        {
            _words.Add(new Word(singleWord));
        }
    }
    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }
        return true;
    }
    public void HideRandomWords(int numberToHide)
    {
        Random random = new Random();

        for (int i = 0; i < numberToHide; i++)
        {   
            if (IsCompletelyHidden())
            {
                break;
            }
            int index = random.Next(_words.Count);

            while (_words[index].IsHidden())
            {
                index = random.Next(_words.Count);
            }

            _words[index].Hide();
        }
    }

    public void DisplayText()
    {
        Console.WriteLine($"{_reference.GetDisplayText()}");
        foreach (Word word in _words)
        {
            Console.Write($"{word.GetDisplayText()} ");
        }
        Console.WriteLine("\n");
    }
}