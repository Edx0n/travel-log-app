using TravelLog.Models;

namespace TravelLog.Stores;

public class TripStore
{
    private readonly List<Trip> _trips = new()
    {
        new Trip(Guid.NewGuid(), "Tokyo, Japan", DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-5), "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf", new List<Expense> { new("Sushi", 50, "Food"), new("Train Pass", 120, "Transport") }),
        new Trip(Guid.NewGuid(), "Paris, France", DateTime.Now.AddDays(-30), DateTime.Now.AddDays(-20), "https://images.unsplash.com/photo-1502602898657-360183182143", new List<Expense> { new("Museum", 30, "Entertainment") })
    };

    public List<Trip> GetAll() => _trips;
    public Trip? GetById(Guid id) => _trips.FirstOrDefault(t => t.Id == id);
    public void Add(Trip trip) => _trips.Add(trip);
    public bool Remove(Guid id) => _trips.RemoveAll(t => t.Id == id) > 0;
    public void Update(Trip trip) 
    {
        var index = _trips.FindIndex(t => t.Id == trip.Id);
        if (index != -1) _trips[index] = trip;
    }
}