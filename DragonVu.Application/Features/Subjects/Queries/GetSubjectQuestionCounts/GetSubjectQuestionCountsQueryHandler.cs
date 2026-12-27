using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Queries.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DragonVu.Application.Features.Subjects.Queries.GetSubjectQuestionCounts;

public sealed class GetSubjectQuestionCountsQueryHandler
    : IQueryHandler<GetSubjectQuestionCountsQuery, Dictionary<int, int>>
{
    private readonly AppDbContext _context;

    public GetSubjectQuestionCountsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Dictionary<int, int>> HandleAsync(
        GetSubjectQuestionCountsQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _context.questions
            .Where(q => q.Status == QuestionStatus.Approved)
            .GroupBy(q => q.SubjectId)
            .Select(g => new { SubjectId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.SubjectId, x => x.Count, cancellationToken);
    }
}
