using DragonVu.Application.Features.Quiz.Responses;
using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Queries.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DragonVu.Application.Features.Quiz.Queries.StartQuickQuiz;

public sealed class StartQuickQuizQueryHandler
    : IQueryHandler<StartQuickQuizQuery, StepQuizVM?>
{

    private readonly AppDbContext _context;

    public StartQuickQuizQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StepQuizVM?> HandleAsync(
        StartQuickQuizQuery query,
        CancellationToken cancellationToken = default)
    {
        

        IQueryable<Question> questionsQuery = _context.questions
            .Where(q => q.SubjectId == query.SubjectId && q.Status == QuestionStatus.Approved && (query.ChapterId == null || q.ChapterId == query.ChapterId))
            .OrderBy(q => Guid.NewGuid());

        if (query.QuestionCount is > 0)
        {
            questionsQuery = questionsQuery.Take(query.QuestionCount.Value);
        }

        var questionIds = await questionsQuery
            .Select(q => q.Id)
            .ToListAsync(cancellationToken);

        if (questionIds.Count == 0)
        {
            return null;
        }

        var firstQuestion = await _context.questions
            .FirstAsync(q => q.Id == questionIds[0] && q.Status == QuestionStatus.Approved, cancellationToken);

        return new StepQuizVM
        {
            QuestionIds = questionIds,
            CurrentIndex = 0,
            Score = 0,
            SubjectId = query.SubjectId,
            CurrentQuestion = firstQuestion
        };
    }
}
