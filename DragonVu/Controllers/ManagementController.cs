using DragonVu.Application.Features.Chapters.Command.AddChapter;
using DragonVu.Application.Features.Chapters.Command.DeleteChapter;
using DragonVu.Application.Features.Chapters.Command.UpdateChapter;
using DragonVu.Application.Features.Chapters.Queries.GetChapters;
using DragonVu.Application.Features.Colleges.Command.AddCollege;
using DragonVu.Application.Features.Colleges.Command.DeleteCollege;
using DragonVu.Application.Features.Colleges.Command.UpdateCollege;
using DragonVu.Application.Features.Colleges.Query.GetColleges;
using DragonVu.Application.Features.Questions.Command.ReviewQuestion;
using DragonVu.Application.Features.Questions.Command.ReviewQuestionDeletion;
using DragonVu.Application.Features.Questions.Command.UpdateQuestion;
using DragonVu.Application.Features.Questions.Queries.GetApprovedQuestions;
using DragonVu.Application.Features.Questions.Queries.GetPendingAddQuestions;
using DragonVu.Application.Features.Questions.Queries.GetPendingDeleteQuestions;
using DragonVu.Application.Features.Statistics.Queries.GetManagementDashboard;
using DragonVu.Application.Features.Statistics.Queries.GetManageUsers;
using DragonVu.Application.Features.Statistics.Queries.GetStatistics;
using DragonVu.Application.Features.Subjects.Command.AddSubject;
using DragonVu.Application.Features.Subjects.Command.DeleteSubject;
using DragonVu.Application.Features.Subjects.Command.UpdateSubject;
using DragonVu.Application.Features.Subjects.Queries.GetSubjects;
using DragonVu.Application.Features.Users.Command.AdminResetPassword;
using DragonVu.Application.Features.Users.Command.AssignRole;
using DragonVu.Application.Features.Users.Command.DeleteUser;
using DragonVu.Application.Features.Users.Command.SetUserActive;
using DragonVu.Application.Features.Users.Queries.GetUsersWithRoles;
using DragonVu.Enums;
using DragonVu.Models;
using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DragonVu.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class ManagementController : Controller
    {
        private readonly ICommandMediator _commandMediator;
        private readonly IQueryMediator _queryMediator;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManagementController(
            ICommandMediator commandMediator,
            IQueryMediator queryMediator,
            UserManager<ApplicationUser> userManager)
        {
            _commandMediator = commandMediator;
            _queryMediator = queryMediator;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin,Editor")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManagementDashboard()
        {
            var dashboard = await _queryMediator.QueryAsync(new GetManagementDashboardQuery());

            ViewBag.NewQuestions = dashboard.NewQuestions;
            ViewBag.DeleteRequests = dashboard.DeleteRequests;
            ViewBag.ApprovedQuestions = dashboard.ApprovedQuestions;
            ViewBag.SubjectsCount = dashboard.SubjectsCount;
            ViewBag.StaffCount = dashboard.StaffCount.ToString();
            ViewBag.UsersCount = dashboard.UsersCount.ToString();
            ViewBag.CollegesCount = dashboard.CollegesCount;
            ViewBag.ChaptersCount = dashboard.ChaptersCount;

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddRoles()
        {
            await SetUsersWithRolesViewBagAsync();

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRoles(string? dummy = null)
        {
            var username = Request.Form["Username"].ToString();
            var role = Request.Form["Role"].ToString();

            var result = await _commandMediator.SendAsync(new AssignRoleCommand(username, role));

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("AddRoles");
            }

            TempData["ErrorMessage"] = result.Message;
            await SetUsersWithRolesViewBagAsync();

            return View("AddRoles");
        }
       

        [HttpGet]
        public async Task<IActionResult> AddSubjects()
        {
            ViewBag.Subjects = await _queryMediator.QueryAsync(new GetSubjectsQuery());

            var colleges = await _queryMediator.QueryAsync(new GetCollegesQuery());
            ViewBag.Colleges = colleges
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList();
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSubjects(Subject subject)
        {
            ViewBag.Subjects = await _queryMediator.QueryAsync(new GetSubjectsQuery());

            var colleges = await _queryMediator.QueryAsync(new GetCollegesQuery());
            ViewBag.Colleges = colleges
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList();

            await _commandMediator.SendAsync(
                new AddSubjectCommand(subject.Id, subject.Name,  subject.Year , subject.CollegeId));

            TempData["SuccessMessage"] = "تم إضافة المادة بنجاح";
            return RedirectToAction("AddSubjects");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSubject(int id, string name, int year, int? collegeId)
        {
            var command = new UpdateSubjectCommand(id, name, year, collegeId);
            var result = await _commandMediator.SendAsync(command);
            if (result == true)
                TempData["SuccessMessage"] = "تم تحديث المادة بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدث مشكلة اثناء تحديث المادة";
            return RedirectToAction("AddSubjects");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSubject()
        {
            ViewBag.Subjects = await _queryMediator.QueryAsync(new GetSubjectsQuery());

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            await _commandMediator.SendAsync(new DeleteSubjectCommand(id));

            return RedirectToAction("AddSubjects");
        }

        [HttpGet]
        public async Task<IActionResult> AddChapters()
        {
            ViewBag.Chapters = await _queryMediator.QueryAsync(new GetChaptersQuery());

            var subjects = await _queryMediator.QueryAsync(new GetSubjectsQuery());
            ViewBag.Subjects = subjects
                .Select(s => new SelectListItem(s.Name, s.Id.ToString()))
                .ToList();

            return View(new Chapter());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddChapters(Chapter chapter)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Chapters = await _queryMediator.QueryAsync(new GetChaptersQuery());

                var subjects = await _queryMediator.QueryAsync(new GetSubjectsQuery());
                ViewBag.Subjects = subjects
                    .Select(s => new SelectListItem(s.Name, s.Id.ToString()))
                    .ToList();
                return View(chapter);
            }

            await _commandMediator.SendAsync(
                new AddChapterCommand(chapter.SubjectId, chapter.Name, chapter.Number));

            TempData["SuccessMessage"] = "تم إضافة الفصل بنجاح";
            return RedirectToAction("AddChapters");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateChapter(int id, int subjectId, string name, int number)
        {
            var result = await _commandMediator.SendAsync(
                new UpdateChapterCommand(id, subjectId, name, number));

            if (result == true)
                TempData["SuccessMessage"] = "تم تحديث الفصل بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدثت مشكلة أثناء تحديث الفصل";

            return RedirectToAction("AddChapters");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteChapter(int id)
        {
            var result = await _commandMediator.SendAsync(new DeleteChapterCommand(id));

            if (result == true)
                TempData["SuccessMessage"] = "تم حذف الفصل بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدثت مشكلة أثناء حذف الفصل";

            return RedirectToAction("AddChapters");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AproveQuestions()
        {
            var pendingQuestions = await _queryMediator.QueryAsync(new GetPendingAddQuestionsQuery());

            return View(pendingQuestions);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AproveQuestions(int QuestionId, string actionType)
        {
            if (actionType is "approve" or "reject")
            {
                await _commandMediator.SendAsync(
                    new ReviewQuestionCommand(QuestionId, actionType == "approve"));
            }

            return RedirectToAction("AproveQuestions");
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRequests()
        {
            var pendingDeleteQuestions = await _queryMediator.QueryAsync(new GetPendingDeleteQuestionsQuery());

            return View(pendingDeleteQuestions);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRequests(int QuestionId, string actionType)
        {
            if (actionType is "approve" or "reject")
            {
                await _commandMediator.SendAsync(
                    new ReviewQuestionDeletionCommand(QuestionId, actionType == "approve"));
            }

            return RedirectToAction("DeleteRequests");
        }

        public async Task<IActionResult> ShowQuestions(int? SubjectId)
        {
            var subjects = await _queryMediator.QueryAsync(new GetSubjectsQuery());

            ViewBag.Subjects = new SelectList(subjects, "Id", "Name", SubjectId);

            ViewBag.ChaptersList = await _queryMediator.QueryAsync(new GetChaptersQuery());

            ViewBag.QuizTypes = Enum.GetValues<QuizType>()
           .Select(t => new SelectListItem(t.ToString(), ((int)t).ToString()))
           .ToList();

            var questions = await _queryMediator.QueryAsync(new GetApprovedQuestionsQuery(SubjectId));

            return View(questions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShowQuestions(
            int Id,
            int SubjectId,
            int? ChapterId,
            QuizType QuizType,
            int CorrectAnswer,
            string? Text,
            string? AnswerA,
            string? AnswerB,
            string? AnswerC,
            string? AnswerD,
            string? Hint,
            IFormFile? QuestionImage)
        {
            var result = await _commandMediator.SendAsync(new UpdateQuestionCommand(
                Id,
                _userManager.GetUserId(User)!,
                User.IsInRole("Editor"),
                SubjectId,
                QuizType,
                CorrectAnswer,
                Text,
                AnswerA,
                AnswerB,
                AnswerC,
                AnswerD,
                Hint,
                QuestionImage,
                ChapterId));

            if (result.IsNotFound)
            {
                return NotFound();
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", result.Error ?? "Invalid image format");
                return RedirectToAction("ShowQuestions");
            }

            TempData["SuccessMessage"] = "تم تعديل السؤال بنجاح ✅";
            TempData["UpdatedQuestionId"] = Id;

            return RedirectToAction("ShowQuestions");
        }

        [HttpGet("pageNumber")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> StatisticsPage(int pageNumber = 1)
        {

            var statistics = await _queryMediator.QueryAsync(new GetStatisticsQuery(pageNumber));

            return View(statistics);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageUsers()
        {
            var statistics = await _queryMediator.QueryAsync(new GetManageUsersQuery());

            return View(statistics);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageUsers(string id, string action)
        {
            switch (action)
            {
                case "Activate":
                    await _commandMediator.SendAsync(new SetUserActiveCommand(id, true));
                    break;

                case "Deactivate":
                    await _commandMediator.SendAsync(new SetUserActiveCommand(id, false));
                    break;

                case "Delete":
                    await _commandMediator.SendAsync(new DeleteUserCommand(id));
                    break;
            }

            return RedirectToAction("StatisticsPage");
        }

        private async Task SetUsersWithRolesViewBagAsync()
        {
            ViewBag.UsersWithRoles = await _queryMediator.QueryAsync(new GetUsersWithRolesQuery());
        }

       
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminResetPassword()
        {
            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminResetPassword(string userName, string newPassword)
        {
            var command = new AdminResetPasswordCommand(userName, newPassword);
            var result = await _commandMediator.SendAsync(command);
            if (result == true)
                TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدث مشكلة اثناء تغيير كلمة المرور";
            return View();
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddColleges()
        {
            ViewBag.Colleges = await _queryMediator.QueryAsync(new GetCollegesQuery());
            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddColleges(string Name)
        {
             var command = new AddCollegeCommand(Name);
            var result = await _commandMediator.SendAsync(command);
            if (result == true)
                TempData["SuccessMessage"] = "تم إضافة الكلية بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدث مشكلة اثناء إضافة الكلية";
            return RedirectToAction("AddColleges");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCollege(int id , string name)
        {
            var command = new UpdateCollegeCommand(id, name);
            var result = await _commandMediator.SendAsync(command);
            if (result == true)
                TempData["SuccessMessage"] = "تم تحديث الكلية بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدث مشكلة اثناء تحديث الكلية";
            return RedirectToAction("AddColleges");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCollege(int  id)
        {
            var command = new DeleteCollegeCommand(id);
            var result = await _commandMediator.SendAsync(command);
            if (result == true)
                TempData["SuccessMessage"] = "تم حذف الكلية بنجاح";
            else if (result == false)
                TempData["ErrorMessage"] = "حدث مشكلة اثناء حذف الكلية";
            return RedirectToAction("AddColleges");
        }



    }
}
