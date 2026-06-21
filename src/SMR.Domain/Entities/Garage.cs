namespace SMR.Domain.Entities;

/// <summary>
/// A physical branch/location at which the SMR team operates.
/// Supports the multi-branch requirement: every mechanic and reservation
/// is scoped to exactly one garage.
/// </summary>
public class Garage
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Street { get; set; } = string.Empty;

    public string Town { get; set; } = string.Empty;

    public ICollection<Mechanic> Mechanics { get; set; } = new List<Mechanic>();

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
