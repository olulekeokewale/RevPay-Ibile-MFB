using Acds.Core.CommonHelper;
using Acds.RevPayClient.WebCore.ViewModels.Reports;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Models.Reports
{
    public class ReportFilterViewModel
    {
        public ReportFilterEnum ReportFilterTypeId { get; set; }
        public IList<SelectListItem> ReportFilterTypes { get; set; }
        public string ReportFilterTypeValue { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ReportFilterViewModel ()
        {

            var filterTypes = EnumExtensions.GetSelectListItems<ReportFilterEnum>();
            this.ReportFilterTypes = new List<SelectListItem>();
            foreach (var item in filterTypes)
            {
                this.ReportFilterTypes.Add(new SelectListItem { Text = item.Text.ToString(), Value = item.Value });
            }


        }
    }
}
