namespace MovieBookingSystem.Domain.Entities;

public class Seat : EntityBase
{
    public int RowNumber { get; set; }
    public int ColumnNumber { get; set; }
    public SeatType Type { get; set; }
    public bool IsReserved {  get; set; }
    public int? ReservedBy {  get; set; }
    public required Show Show { get; set; }
}

public enum SeatType
{
    Regular,
    Premium,
    Accessible
}