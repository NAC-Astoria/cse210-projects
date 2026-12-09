public class ReceptionEvent : Event
{
    private bool _rsvp;

    public ReceptionEvent(string eventType, string title, string desciption, string date, string time, Address address, bool rsvp)
    : base(eventType, title, desciption, date, time, address)
    {
        _rsvp = rsvp;
    }
    public string SetRsvp()
    {
        if (_rsvp == true)
        {
            return "Yes";
        }
        else
        {
            return "No";
        }
    }
    public string GetFullDetails()
    {
        return $"{GetStandardDetails()} \nRSVP: {SetRsvp()}";
    }
}