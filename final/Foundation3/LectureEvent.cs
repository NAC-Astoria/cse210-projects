public class LectureEvent : Event
{
    private string _speaker;
    private int _capacity;

    public LectureEvent(string eventType, string title, string desciption, string date, string time, Address address, string speaker, int capacity)
    : base(eventType, title, desciption, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
    public string GetFullDetails()
    {
        return $"{GetStandardDetails()} \nSpeaker: {_speaker} \nMaximum Capacity: {_capacity}";
    }
}