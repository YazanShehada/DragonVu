using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Chapters.Command.AddChapter;

public sealed class AddChapterCommandHandler : ICommandHandler<AddChapterCommand, int>
{
    private readonly AppDbContext _context;

    public AddChapterCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> HandleAsync(
        AddChapterCommand command,
        CancellationToken cancellationToken = default)
    {
        var chapter = new Chapter
        {
            SubjectId = command.SubjectId,
            Name = command.Name,
            Number = command.Number,
            CreatedAt = DateTime.UtcNow
        };

        _context.Chapters.Add(chapter);
        await _context.SaveChangesAsync(cancellationToken);

        return chapter.Id;
    }
}
