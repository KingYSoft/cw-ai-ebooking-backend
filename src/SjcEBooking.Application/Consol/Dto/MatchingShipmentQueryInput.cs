namespace SjcEBooking.Application.Consol.Dto
{
    public class MatchingShipmentQueryInput
    {
        public string con_transport_mode { get; set; }
        public string shipment_number { get; set; }
        public string origin { get; set; }
        public string destination { get; set; }
        public string etd_from { get; set; }
        public string etd_to { get; set; }
    }
}
