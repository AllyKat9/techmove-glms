using TechMoveGLMS_Web.Models;

namespace TechMoveGLMS_Web.Data.DTOs
{
    public class ContractCreateDto
    {
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ContractStatus Status { get; set; }
        public ServiceLevel ServiceLevel { get; set; }
    }
}
