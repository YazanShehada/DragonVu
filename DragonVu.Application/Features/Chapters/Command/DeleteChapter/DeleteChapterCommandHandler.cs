using DragonVu.Data;
using LiteBus.Commands.Abstractions;

namespace DragonVu.Application.Features.Chapters.Command.DeleteChapter;

public sealed class DeleteChapterCommandHandler : ICommandHandler<DeleteChapterCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteChapterCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HandleAsync(
        DeleteChapterCommand command,
        CancellationToken cancellationToken = default)
    {
        var chapter = await _context.Chapters.FindAsync([command.Id], cancellationToken);
        if (chapter is null)
        {
            return false;
        }

        _context.Chapters.Remove(chapter);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
