using System.ComponentModel.DataAnnotations;
using CashRadar.Models.Enums;

namespace CashRadar.ViewModels.Atm
{
    /// <summary>
    /// Form ViewModel for creating and editing ATMs. Excludes server-controlled fields (AtmId, IsActive, CreatedAtUtc).
    /// </summary>
    public class AtmFormViewModel
    {
        [Required(ErrorMessage = "ATM code is required.")]
        [StringLength(50, ErrorMessage = "ATM code cannot exceed 50 characters.")]
        [RegularExpression(@"^[A-Za-z0-9][A-Za-z0-9\-_]*$", ErrorMessage = "ATM code may contain only letters, digits, hyphens, and underscores.")]
        [Display(Name = "ATM Code")]
        public string AtmCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Branch name is required.")]
        [StringLength(150, ErrorMessage = "Branch name cannot exceed 150 characters.")]
        [Display(Name = "Branch Name")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(255, ErrorMessage = "Address cannot exceed 255 characters.")]
        [Display(Name = "Address Line")]
        public string AddressLine { get; set; } = string.Empty;

        [Required(ErrorMessage = "Area is required.")]
        [StringLength(100, ErrorMessage = "Area cannot exceed 100 characters.")]
        [Display(Name = "Area")]
        public string Area { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required.")]
        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters.")]
        [Display(Name = "State")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "PIN code is required.")]
        [StringLength(10, ErrorMessage = "PIN code cannot exceed 10 characters.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "PIN code must be a valid 6-digit number.")]
        [Display(Name = "PIN Code")]
        public string PinCode { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "Contact details cannot exceed 150 characters.")]
        [Display(Name = "Contact Details")]
        public string? ContactDetails { get; set; }

        [Required(ErrorMessage = "Operational status is required.")]
        [EnumDataType(typeof(OperationalStatus), ErrorMessage = "Select a valid operational status.")]
        [Display(Name = "Operational Status")]
        public OperationalStatus OperationalStatus { get; set; } = OperationalStatus.Active;

        /// <summary>
        /// Base64-encoded optimistic concurrency token used on Edit requests.
        /// </summary>
        public string? RowVersion { get; set; }

        /// <summary>
        /// Selected AtmServiceType IDs posted from checkboxes on Create/Edit forms.
        /// </summary>
        public List<long> SelectedServiceIds { get; set; } = [];

        /// <summary>
        /// Available service types rendered as checkboxes (display-only; never trusted on POST).
        /// </summary>
        public List<ServiceCheckboxOptionViewModel> AvailableServices { get; set; } = [];
    }
}
