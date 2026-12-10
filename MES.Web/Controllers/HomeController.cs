
using System.Diagnostics;
using MES.Web.Models;
using MES.Web.Services;
using MES.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DashboardService _dashboardService;

        public HomeController(
            ILogger<HomeController> logger,
            DashboardService dashboardService)
        {
            _logger = logger;
            _dashboardService = dashboardService;
        }

        [Authorize(Policy = "Dashboard.View")]

        public async Task<IActionResult> Index()
        {
            // �I�s MES.API�A���o�u������O���
            var dashboardData =
                await _dashboardService.GetDashboardSummaryAsync();

            // �N API ����ഫ�������ϥΪ� ViewModel
            var model = new DashboardViewModel
            {
                TodayProduction = dashboardData.TodayProduction,
                TodayCompleted = dashboardData.TodayCompleted,
                PendingOrders = dashboardData.PendingOrders,

                // �~��έp�ثe�|���걵�~��޲z API
                QualityIssues = 0,
                DefectQuantity = 0,

                WeeklyProduction = dashboardData.WeeklyProduction
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
