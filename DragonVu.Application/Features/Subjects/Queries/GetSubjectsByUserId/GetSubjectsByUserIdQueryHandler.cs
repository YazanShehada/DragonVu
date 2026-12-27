using DragonVu.Data;
using DragonVu.Models;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; // Namespace containing Subject

namespace DragonVu.Application.Features.Subjects.Queries.GetSubjectsByUserId
{
    public class GetSubjectsByUserIdQueryHandler(AppDbContext context , UserManager<ApplicationUser> userManager)
        : IQueryHandler<GetSubjectsByUserIdQuery, IReadOnlyList<Subject>>
    {
        public async Task<IReadOnlyList<Subject>> HandleAsync(
            GetSubjectsByUserIdQuery message,
            CancellationToken cancellationToken = default
        )
        {
            var user = await userManager.FindByIdAsync(message.userId);

            if (user == null)
            {
                throw new InvalidOperationException($"User with ID '{message.userId}' not found.");
            }

            var role = await userManager.GetRolesAsync(user);

            

            if (role.Contains("Admin"))
            {
                return await context.subjects
                .ToListAsync(cancellationToken);

            }
            else
            {

                return await context.subjects
                     .Where(s => s.CollegeId == user.CollegeId)
                     .ToListAsync(cancellationToken);
            }
        }
    }
}
