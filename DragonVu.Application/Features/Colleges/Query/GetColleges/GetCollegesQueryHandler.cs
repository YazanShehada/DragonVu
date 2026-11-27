using DragonVu.Application.Features.Colleges.Response;
using DragonVu.Data;
using DragonVu.Application.Features.Colleges.Query.GetColleges;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using LiteBus.Queries.Abstractions;
using LiteBus.Messaging.Abstractions;

namespace DragonVu.Application.Features.Colleges.Query.GetColleges
{
    public class GetCollegesQueryHandler(AppDbContext context) : IQueryHandler<GetCollegesQuery, List<CollegeResponse>>
    {
       async Task<List<CollegeResponse>> IAsyncMessageHandler<GetCollegesQuery, List<CollegeResponse>>.HandleAsync(GetCollegesQuery message, CancellationToken cancellationToken)
        {
            var colleges = await context.Colleges
                .ToListAsync(cancellationToken);

            List<CollegeResponse> collegeResponses = new List<CollegeResponse>();

            foreach (var college in colleges)
            {
                collegeResponses.Add(new CollegeResponse(college.Id, college.Name));

            }

            return collegeResponses;
        }
    }
}
