using DragonVu.Models;
using LiteBus.Queries.Abstractions;

namespace DragonVu.Application.Features.Chapters.Queries.GetChapters;

public sealed record GetChaptersQuery : IQuery<IReadOnlyList<ChaptersResponse>>;


public record ChaptersResponse
{
    public Chapter? Chapters { get; set; } 

    public int? QuestionCount { get; set; }
    
}