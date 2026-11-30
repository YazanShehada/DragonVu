using DragonVu.Models;
using LiteBus.Queries.Abstractions;

namespace DragonVu.Application.Features.Chapters.Queries.GetChapters;

public sealed record GetChaptersQuery : IQuery<IReadOnlyList<Chapter>>;
