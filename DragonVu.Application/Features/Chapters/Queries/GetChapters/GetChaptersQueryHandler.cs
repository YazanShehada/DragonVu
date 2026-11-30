using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Queries.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DragonVu.Application.Features.Chapters.Queries.GetChapters;

public sealed class GetChaptersQueryHandler
    : IQueryHandler<GetChaptersQuery, IReadOnlyList<Chapter>>
{
    private readonly AppDbContext _context;

    public GetChaptersQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Chapter>> HandleAsync(
        GetChaptersQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _context.Chapters
            .Include(c => c.Subject)
            .OrderBy(c => c.SubjectId)
            .ThenBy(c => c.Number)
            .ToListAsync(cancellationToken);
    }
}
