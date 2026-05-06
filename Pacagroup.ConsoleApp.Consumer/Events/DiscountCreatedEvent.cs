using Pacagroup.Domain.Enums;

namespace Pacagroup.Domain.Events
{
    public class DiscountCreatedEvent
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Percent { get; set; }
        public DiscountStatus Status { get; set; }
    }
}
