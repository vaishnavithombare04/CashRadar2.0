using System.ComponentModel.DataAnnotations;

namespace CashRadar.ViewModels.Atm
{
    public class ServiceCheckboxOptionViewModel
    {
        public long ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    public class AtmServiceTypeItemViewModel
    {
        public long ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int AssignedAtmCount { get; set; }
    }

    public class AtmServiceTypeFormViewModel
    {
        [Required(ErrorMessage = "Service name is required.")]
        [StringLength(100, ErrorMessage = "Service name cannot exceed 100 characters.")]
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; } = string.Empty;
    }

    public class AtmServiceTypesPageViewModel
    {
        public IReadOnlyList<AtmServiceTypeItemViewModel> Services { get; set; } = [];
        public AtmServiceTypeFormViewModel NewService { get; set; } = new();
    }
}
