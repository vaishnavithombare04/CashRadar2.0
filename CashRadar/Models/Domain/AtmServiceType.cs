using System.ComponentModel.DataAnnotations;

namespace CashRadar.Models.Domain
{
    public class AtmServiceType
    {
        public long ServiceId { get; set; }

        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        public ICollection<AtmServiceMapping> AtmMappings { get; set; } = new List<AtmServiceMapping>();
    }

    public class AtmServiceMapping
    {
        public long AtmId { get; set; }
        public Atm Atm { get; set; } = null!;

        public long ServiceId { get; set; }
        public AtmServiceType ServiceType { get; set; } = null!;
    }
}

