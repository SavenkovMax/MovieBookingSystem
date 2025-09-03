namespace MovieBookingSystem.Domain.Enums;

public enum PermissionType
{
    MovieRead = 1,
    MovieCreate,
    AccountManage,
    BookingCreate,
    BookingCancelOwn,
    BookingCancelAny,
    CinemaManage,
    UserAdministration
}
