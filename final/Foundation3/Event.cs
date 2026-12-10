public class Event
{
    private string _eventType;
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public Event(string eventType, string title, string desciption, string date, string time, Address address)
    {
        _eventType = eventType;
        _title = title;
        _description = desciption;
        _date = date;
        _time = time;
        _address = address;
    }
    public string GetStandardDetails()
    {
        return $"\n-- {_title} -- \nWhat: {_description} \nWhen: {_date} @{_time} \nWhere: {_address.GetFullAddress()}";
    }
    public string GetShortDescription()
    {
        return $"\n-- {_title} -- \nEvent Type: {_eventType} \nWhen: {_date}";
    }
}