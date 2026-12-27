using LiteBus.Queries.Abstractions;

namespace DragonVu.Application.Features.Subjects.Queries.GetSubjectQuestionCounts;

public sealed record GetSubjectQuestionCountsQuery : IQuery<Dictionary<int, int>>;
