using Microsoft.AspNetCore.Mvc;
using TravelLog.Models;
using TravelLog.Stores;

namespace TravelLog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController : ControllerBase
{
    private readonly TripStore _store;
    public TripsController(TripStore store) => _store = store;

    [HttpGet]
    public IActionResult GetAll() => Ok(_store.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(Guid id) => _store.GetById(id) is { } trip ? Ok(trip) : NotFound();

    [HttpPost]
    public IActionResult Create(CreateTripRequest req)
    {
        var trip = new Trip(Guid.NewGuid(), req.Destination, req.ArrivalDate, req.DepartureDate, req.PhotoUrl, req.Expenses);
        _store.Add(trip);
        return CreatedAtAction(nameof(Get), new { id = trip.Id }, trip);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id) => _store.Remove(id) ? NoContent() : NotFound();

    [HttpGet("analytics")]
    public IActionResult GetAnalytics()
    {
        var summary = _store.GetAll().SelectMany(t => t.Expenses)
            .GroupBy(e => e.Category)
            .Select(g => new ExpenseSummary(g.Key, g.Sum(e => e.Amount)));
        return Ok(summary);
    }
}