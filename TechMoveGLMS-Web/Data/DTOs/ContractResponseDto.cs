using TechMoveGLMS_Web.Models;

namespace TechMoveGLMS_Web.Data.DTOs
{
    public class ContractResponseDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientRegion { get; set; } 
        public string ClientContactDetails { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ContractStatus Status { get; set; }
        public ServiceLevel ServiceLevel { get; set; }
        public string? SignedAgreementPath { get; set; }
        public string? OriginalFileName { get; set; }
        public bool IsActive { get; set; }
        public bool CanCreateServiceRequest { get; set; }
    }
}
