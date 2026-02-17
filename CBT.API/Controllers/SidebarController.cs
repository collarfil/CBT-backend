using CBT.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CBT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SidebarController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetSidebar()
        {
            var menu = new List<SidebarItemDto>
            {
                // ================= DASHBOARD =================
                new SidebarItemDto
                {
                    Label = "Dashboard",
                    Icon = "dashboard",
                    Route = "/admin"
                },

                // ================= EXAMS =================
                new SidebarItemDto
                {
                    Label = "Exams",
                    Icon = "assignment",
                    Children = new List<SidebarItemDto>
                    {
                        new SidebarItemDto
                        {
                            Label = "Exams",
                            Route = "/admin/exams"
                        },
                        new SidebarItemDto
                        {
                            Label = "Exam Types",
                            Route = "/admin/exam-types"
                        },
                        new SidebarItemDto
                        {
                            Label = "Exam Sessions",
                            Route = "/admin/exam-sessions"
                        },
                        new SidebarItemDto
                        {
                            Label = "Exam Results",
                            Route = "/admin/exam-results"
                        }
                    }
                },

                // ================= QUESTIONS =================
                new SidebarItemDto
                {
                    Label = "Question Bank",
                    Icon = "quiz",
                    Children = new List<SidebarItemDto>
                    {
                        new SidebarItemDto
                        {
                            Label = "Questions",
                            Route = "/admin/questions"
                        },
                        new SidebarItemDto
                        {
                            Label = "Options",
                            Route = "/admin/options"
                        },
                        new SidebarItemDto
                        {
                            Label = "Responses",
                            Route = "/admin/responses"
                        }
                    }
                },

                // ================= ACADEMICS =================
                new SidebarItemDto
                {
                    Label = "Academics",
                    Icon = "school",
                    Children = new List<SidebarItemDto>
                    {
                        new SidebarItemDto
                        {
                            Label = "Subjects",
                            Route = "/admin/subjects"
                        },
                        new SidebarItemDto
                        {
                            Label = "Grades",
                            Route = "/admin/grades"
                        }
                    }
                },

                // ================= USERS =================
                new SidebarItemDto
                {
                    Label = "Users",
                    Icon = "people",
                    Children = new List<SidebarItemDto>
                    {
                        new SidebarItemDto
                        {
                            Label = "Manage Users",
                            Route = "/admin/users"
                        },
                        new SidebarItemDto
                        {
                            Label = "Roles",
                            Route = "/admin/roles"
                        }
                    }
                },

                // ================= PROCTORING =================
                new SidebarItemDto
                {
                    Label = "Proctoring",
                    Icon = "visibility",
                    Children = new List<SidebarItemDto>
                    {
                        new SidebarItemDto
                        {
                            Label = "Proctor Logs",
                            Route = "/admin/proctor-logs"
                        }
                    }
                },

                // ================= COMMUNICATION =================
                new SidebarItemDto
                {
                    Label = "Communication",
                    Icon = "notifications",
                    Children = new List<SidebarItemDto>
                    {
                        new SidebarItemDto
                        {
                            Label = "Messages",
                            Route = "/admin/messages"
                        },
                        new SidebarItemDto
                        {
                            Label = "Notifications",
                            Route = "/admin/notifications"
                        }
                    }
                },

                // ================= REPORTS =================
                new SidebarItemDto
                {
                    Label = "Reports",
                    Icon = "bar_chart",
                    Route = "/admin/reports"
                },

                // ================= SETTINGS =================
                new SidebarItemDto
                {
                    Label = "Settings",
                    Icon = "settings",
                    Route = "/admin/settings"
                }
            };

            return Ok(menu);
        }
    }
}
