using DashboardPenjualan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DashboardPenjualan.Controllers
{
    public class SalesController : Controller
    {
        private static List<SalesData> sales = new List<SalesData>
    {
        // Data 12 bulan terakhir untuk Category A & B
        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-11), Amount=150 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-11), Amount=320 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-10), Amount=170 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-10), Amount=110 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-9), Amount=200 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-9), Amount=450 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-8), Amount=180 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-8), Amount=370 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-7), Amount=210 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-7), Amount=160 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-6), Amount=230 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-6), Amount=100 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-5), Amount=250 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-5), Amount=580 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-4), Amount=240 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-4), Amount=420 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-3), Amount=260 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-3), Amount=110 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-2), Amount=270 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-2), Amount=530 },

        new SalesData { Category="A", Month=DateTime.Now.AddMonths(-1), Amount=290 },
        new SalesData { Category="B", Month=DateTime.Now.AddMonths(-1), Amount=440 },

        new SalesData { Category="A", Month=DateTime.Now, Amount=310 },
        new SalesData { Category="B", Month=DateTime.Now, Amount=360 },
    };

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetSales(string category)
        {
            var endDate = DateTime.Now;
            var startDate = endDate.AddMonths(-11);

            var filtered = sales
                .Where(x => x.Month >= startDate && x.Month <= endDate)
                .Where(x => category == "All" || x.Category == category)
                .GroupBy(x => new { x.Month.Year, x.Month.Month })
                .Select(g => new {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Amount = g.Sum(x => x.Amount)
                })
                .OrderBy(x => DateTime.ParseExact(x.Month, "MMM yyyy", null))
                .ToList();

            return Json(filtered, JsonRequestBehavior.AllowGet);
        }
    }
}