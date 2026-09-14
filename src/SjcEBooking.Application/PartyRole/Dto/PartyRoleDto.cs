namespace SjcEBooking.Application.PartyRole.Dto
{
    public class PartyRoleDto
    {
        public long id { get; set; }
        public string pk { get; set; }
        public string code { get; set; }
        public string description { get; set; }
        public int is_active { get; set; } = 1;
    }
}
