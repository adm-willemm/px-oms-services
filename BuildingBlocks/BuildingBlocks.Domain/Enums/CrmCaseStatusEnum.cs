namespace BuildingBlocks.Domain.Enums;

public enum CrmCaseStatusEnum : int
{
    New = 1,    // New
    Assigned = 2,   // Assigned
    Acknowledged = 3,   // Acknowledged
    Resolved = 4,   // Resolved
    Closed = 5,  // Closed
    Pending = 6,  // Pending
    AssetSerialNumberMismatch = 7,    // AssetSerialNumberMismatch
    //CLSD = 8,  // Closed - Note: Duplicate, commented out.
    InProgress = 9,  // In Progress
    InTransit = 10, // InTransit
    UnableToUpdateEvolution = 11,  // OBS - UnableToUpdateEvolution
    ReAssign = 12,  // Re-assign 
    Cancelled = 13  // Cancelled 
}
