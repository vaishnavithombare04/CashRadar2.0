using CashRadar.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace CashRadar.ViewModels.Issue
{
    public class IssueReportViewModel
    {
        [Range(1, long.MaxValue, ErrorMessage ="Please select an ATM.")]
        public long AtmId { get; set; }

        [Required(ErrorMessage ="Please Select an Issue Type")]
        [EnumDataType(typeof(IssueType))]
        public IssueType? IssueType { get; set; }

        [Required(ErrorMessage ="Please enter the issue description")]
        [StringLength(1000,ErrorMessage ="Description cannot exceed 1000 character.")]
        public string Description { get; set; } = string.Empty;

    }
}
