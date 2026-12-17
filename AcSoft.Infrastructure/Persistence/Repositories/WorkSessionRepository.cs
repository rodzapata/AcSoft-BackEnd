using AcSoft.Application.Abstractions.Persistence;
using AcSoft.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcSoft.Infrastructure.Persistence.Repositories;

public sealed class WorkSessionRepository : IWorkSessionRepository
{
    private readonly AcDbContext _context;

    public WorkSessionRepository(AcDbContext context)
    {
        _context = context;
    }

    public async Task<WorkSession?> GetActiveByTechnicianAsync(
        Guid technicianId,
        CancellationToken cancellationToken = default)
    {
        return await _context.WorkSessions
            .FirstOrDefaultAsync(
                x => x.TechnicianId == technicianId &&
                     x.EndedAt == null,
                cancellationToken);
    }

    public async Task AddAsync(
        WorkSession workSession,
        CancellationToken cancellationToken = default)
    {
        await _context.WorkSessions.AddAsync(
            workSession,
            cancellationToken);
    }
}
