using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystem.Common.OtherModels
{
    public class PageFilterMstItem
    {
        public string Keyword { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public int PageIndex { get; set; } = 1;
        public int RecordPerPage { get; set; } = 100;
    }
    public class PageFilterProjectTemplate
    {
        public string PTName { get; set; }
        public int PageIndex { get; set; } = 1;
        public int RecordPerPage { get; set; } = 100;

    }
    public class PageFilterItemCalc
    {
        public string ItemCode { get; set; }
        public int PageIndex { get; set; } = 1;
        public int RecordPerPage { get; set; } = 100;
    }
}
