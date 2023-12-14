namespace BuildingBlocks.Domain.Enums;

public enum StockTicketStatusEnum : int
{
    Acknowledged = 1,    // Acknowledged
    Approved = 2,   // Approved
    Arrived = 3,   // Arrived
    Cancelled = 4,   // Cancelled
    Dispatched = 5,  // Dispatched
    EnRoute = 6,  // En-Route
    New = 7,    // New
    Picked = 8,  // Picked
    Processing = 9,  // Processing
    Received = 10, // Received
    Submitted = 11  // Submitted 
}
