using DragonVu.Application.Features.Quiz.Responses;
using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Commands.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DragonVu.Application.Features.Quiz.Command.SubmitQuizStep;

public sealed class SubmitQuizStepCommandHandler
    : ICommandHandler<SubmitQuizStepCommand, QuizStepResult>
{
    private readonly AppDbContext _context;

    public SubmitQuizStepCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<QuizStepResult> HandleAsync(
        SubmitQuizStepCommand command,
        CancellationToken cancellationToken = default)
    {
        var model = command.Model;

        if (model.QuestionIds.Count == 0
            || model.CurrentIndex < 0
            || model.CurrentIndex >= model.QuestionIds.Count)
        {
            return new QuizStepResult(null, null);
        }

        var questionId = model.QuestionIds[model.CurrentIndex];
        var question = await _context.questions
            .FirstOrDefaultAsync(q => q.Id == questionId && q.Status == QuestionStatus.Approved, cancellationToken);

        if (question is null)
        {
            return new QuizStepResult(null, null);
        }

        model.CurrentQuestion = question;

        // The user asked to move on after reading the hint.
        if (command.Continue)
        {
            return await AdvanceAsync(command, model, cancellationToken);
        }

        if (model.SelectedAnswer == question.CorrectAnswer)
        {
            // Score holds the number of correct answers during the quiz.
            model.Score += 1;
            return await AdvanceAsync(command, model, cancellationToken);
        }

        // Wrong answer: stop and reveal the hint.
        model.ShowHint = true;
        model.Hint = question.Hint;
        model.CurrentQuestion = question;

        return new QuizStepResult(model, null);
    }

    private async Task<QuizStepResult> AdvanceAsync(
        SubmitQuizStepCommand command,
        StepQuizVM model,
        CancellationToken cancellationToken)
    {
        model.CurrentIndex++;

        if (model.CurrentIndex >= model.QuestionIds.Count)
        {
            // Convert correct answers to a score out of 100.
            var finalScore = (int)Math.Round(
                model.Score * 100.0 / model.QuestionIds.Count,
                MidpointRounding.AwayFromZero);

            await SaveResultAsync(command, model, finalScore, cancellationToken);
            return new QuizStepResult(null, finalScore);
        }

        model.CurrentQuestion = await _context.questions
            .FirstAsync(q => q.Id == model.QuestionIds[model.CurrentIndex] && q.Status == QuestionStatus.Approved, cancellationToken);

        model.ShowHint = false;
        model.Hint = string.Empty;
        model.SelectedAnswer = null;

        return new QuizStepResult(model, null);
    }

    private async Task SaveResultAsync(
        SubmitQuizStepCommand command,
        StepQuizVM model,
        int finalScore,
        CancellationToken cancellationToken)
    {
        var averageScore = await _context.results
        .Where(r => r.UserId == command.UserId)   // كويزات المستخدم نفسه
        .Select(r => (double?)r.Score)            // الدرجات الفعلية، لا TotalScore
        .AverageAsync(cancellationToken) ?? finalScore; // أول كويز: درجته هو



        var result = new Result
        {
            UserId = command.UserId,
            SubjectId = model.SubjectId,
            Score = finalScore,
            CreatedAt = DateTime.Now,
            Name = command.Name,
            UserName = command.UserName,
            QuizType = Enums.QuizType.Quick,
            TotalScore = (int)Math.Round(averageScore)
        };

        _context.Add(result);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
