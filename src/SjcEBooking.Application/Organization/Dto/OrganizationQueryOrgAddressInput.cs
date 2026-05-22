using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Organization.Dto
{
    public class OrganizationQueryOrgAddressInput : PagedAndSortedResultRequestDto
    {
        public string query { get; set; }
        /// <summary>
        /// SHIPPER,CONSIGNEE
        /// </summary>
        public string address_type { get; set; }
    }
}