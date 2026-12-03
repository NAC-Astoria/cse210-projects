public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private int _totalComments;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }
    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }
    public void GetComments()
    {
        
    }
    public int GetCommentCount()
    {
        for (int i= 0; i < _comments.Count; i++){
            _totalComments++;
        }
        return _totalComments;
    }
    public void DisplayVideoInfo()
    {
        Console.WriteLine($"{_title} \nBy: {_author} \nLength: {_length} \nComments: {GetCommentCount()}");
        Console.WriteLine();

        foreach (Comment comment in _comments)
        {
            Console.WriteLine($"{comment.GetCommenter()} \n'{comment.GetText()}'");
            Console.WriteLine();
        }
        
    }
}