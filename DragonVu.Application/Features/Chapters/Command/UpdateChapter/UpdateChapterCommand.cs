using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Chapters.Command.UpdateChapter;

public sealed record UpdateChapterCommand(int Id, int SubjectId, string Name, int Number) : ICommand<bool>;
