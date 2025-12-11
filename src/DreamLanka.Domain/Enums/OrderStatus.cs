namespace DreamLanka.Domain.Enums;

public enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Processing = 3,
    ReadyForPickup = 4,
    AssignedToDelivery = 5,
    PickedUp = 6,
    InTransit = 7,
    Delivered = 8,
    Cancelled = 9,
    Rejected = 10
}


