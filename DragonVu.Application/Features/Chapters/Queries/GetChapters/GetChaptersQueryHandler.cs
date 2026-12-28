using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Queries.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DragonVu.Application.Features.Chapters.Queries.GetChapters;

public sealed class GetChaptersQueryHandler
    : IQueryHandler<GetChaptersQuery, IReadOnlyList<ChaptersResponse>>
{
    private readonly AppDbContext _context;

    public GetChaptersQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ChaptersResponse>> HandleAsync(
        GetChaptersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var chapterResponses = await _context
            .Chapters.OrderBy(c => c.SubjectId)
            .ThenBy(c => c.Number)
            .Include(s => s.Subject)
            .Select(c => new ChaptersResponse { Chapters = c, QuestionCount = c.Questions.Count(q => q.Status == QuestionStatus.Approved) })
            .ToListAsync(cancellationToken);

        return chapterResponses;
    }
}
