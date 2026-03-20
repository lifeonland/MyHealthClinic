
namespace MyHealth.Model
{
    public class Tip
    {
        public int TipId { get; set; }

        public System.DateTime Date { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;
    }
}
