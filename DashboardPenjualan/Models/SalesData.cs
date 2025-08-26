using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DashboardPenjualan.Models
{
    public class SalesData
    {
        public string Category { get; set; }   // All, A, B
        public DateTime Month { get; set; }
        public decimal Amount { get; set; }
    }
}