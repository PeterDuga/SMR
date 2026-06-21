namespace SMR.Domain.Entities;

public class Mechanic
{
    public int Id { get; set; }

    public int GarageId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Soft "is this mechanic bookable" flag. Lets admins take a mechanic
    /// out of rotation (e.g. on leave) without deleting history tied to them.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public Garage Garage { get; set; } = null!;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
