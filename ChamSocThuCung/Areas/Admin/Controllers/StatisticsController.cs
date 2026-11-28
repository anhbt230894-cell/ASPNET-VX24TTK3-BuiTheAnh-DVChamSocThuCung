using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChamSocThuCung.Areas.Admin.Controllers;

public class StatisticsController(StatisticsService statistics) : AdminController
{
    [HttpGet]
    public async Task<IActionResult> Index(StatisticsPeriod period = StatisticsPeriod.All) =>
        View(await statistics.GetAsync(period));
}
