using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Chapters.Command.DeleteChapter;

public sealed record DeleteChapterCommand(int Id) : ICommand<bool>;
