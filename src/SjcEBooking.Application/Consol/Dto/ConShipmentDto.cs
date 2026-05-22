namespace SjcEBooking.Application.Consol.Dto;

public class ConShipmentDto
{
    public string pk { get; set; }
    public string shp_origin { get; set; }
    public string shp_consign_no { get; set; }
    public string shp_destination { get; set; }
    public string shp_house_bill { get; set; }
    public int? shp_total_package_count { get; set; }
    public decimal? shp_actual_weight { get; set; }
    public decimal? shp_actual_volume { get; set; }
    public decimal? shp_volume_weight { get; set; }
    public decimal? shp_actual_chargeable { get; set; }
    public string shp_goods_value_currency { get; set; }
    public int? container_count { get; set; }
    public string shipperName { get; set; }
    public string consigneeName { get; set; }
    public string shp_etd { get; set; }
}