
namespace SimpleCRM.Infrastructure.Persistence.Entities;

public enum RequestStatus
{
    New = 0,
    InProgress = 1,
    WaitingForCustomer = 2,
    Resolved = 3,
    Closed = 4
}
