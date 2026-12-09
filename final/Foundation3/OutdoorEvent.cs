public class OutdoorEvent : Event
{
    private string _weatherForcast;

    public OutdoorEvent(string eventType, string title, string desciption, string date, string time, Address address, string weatherForcast)
    : base(eventType, title, desciption, date, time, address)
    {
        _weatherForcast = weatherForcast;
    }
    public string GetFullDetails()
    {
        return $"{GetStandardDetails()} \nWeather Forcast: {_weatherForcast}";
    }
}