using Microsoft.VisualBasic;

public class PromptGenerator
{
    public List<string> _prompts = new List<string>
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What made me laugh today?",
        "What was the yummiest thing I ate today?"
    };

    public List<int> _numbers = new List<int>();
    Random _random = new Random();
    public string GetPrompt()
    {
        if (_numbers.Count >= _prompts.Count)
        {
            _numbers.Clear();
        }
        
        int index;

        do
        {
            index = _random.Next(0, _prompts.Count);
        } while (_numbers.Contains(index));

        _numbers.Add(index);
        return _prompts[index];
    }
}