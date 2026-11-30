using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Chapters.Command.AddChapter;

public sealed record AddChapterCommand(int SubjectId, string Name, int Number) : ICommand<int>;
