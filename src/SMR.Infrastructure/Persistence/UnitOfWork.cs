using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SMR.Application.Common.Exceptions;
using SMR.Application.Interfaces.Repositories;

namespace SMR.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    /// <summary>SQL Server error numbers for unique-index / unique-constraint violations.</summary>
    private static readonly int[] UniqueViolationErrorNumbers = { 2601, 2627 };

    private readonly SmrDbContext _context;

    public UnitOfWork(SmrDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            // Most likely cause in this application: IX_Reservations_MechanicId_StartDate_Unique
            // was hit because two requests raced to book the same mechanic/slot.
            // Translate to an Application-layer exception so the Application/
            // Presentation layers never need to know about EF Core or SqlException.
            throw new SlotUnavailableException();
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex) =>
        ex.InnerException is SqlException sqlException &&
        UniqueViolationErrorNumbers.Contains(sqlException.Number);
}
