using System.ComponentModel.DataAnnotations;

namespace SjcEBooking.Application.Shipment.Dto
{
    /// <summary>
    /// 单独保存 Shipment 单证数据的输入参数。
    /// </summary>
    public class ShipmentSaveDocDataInput : ShipmentSaveDocDataDto
    {
        /// <summary>
        /// Shipment 主键，对应 shp_shipment.pk。
        /// </summary>
        [Required]
        public string shipment_pk { get; set; }

        /// <summary>
        /// job_doc_data.pk，必填，只更新指定单证。
        /// </summary>
        [Required]
        public string doc_data_pk { get; set; }
    }

    /// <summary>
    /// Shipment 单证数据字段。
    /// </summary>
    public class ShipmentSaveDocDataDto
    {
        /// <summary>
        /// 单证类型，原单通常为空，Switch Bill 为 SBL。
        /// </summary>
        public string bill_type { get; set; }

        /// <summary>House bill number。</summary>
        public string housebill_number { get; set; }
        /// <summary>Master bill number。</summary>
        public string masterbill_number { get; set; }
        /// <summary>Shipper code。</summary>
        public string shipper_code { get; set; }
        /// <summary>Shipper name。</summary>
        public string shipper_name { get; set; }
        /// <summary>Shipper name description。</summary>
        public string shipper_name_desc { get; set; }
        /// <summary>Shipper address 1。</summary>
        public string shipper_address1 { get; set; }
        /// <summary>Shipper address 2。</summary>
        public string shipper_address2 { get; set; }
        /// <summary>Shipper address 3。</summary>
        public string shipper_address3 { get; set; }
        /// <summary>Shipper address description。</summary>
        public string shipper_address_desc { get; set; }
        /// <summary>Shipper city。</summary>
        public string shipper_city { get; set; }
        /// <summary>Shipper state。</summary>
        public string shipper_state { get; set; }
        /// <summary>Shipper postal。</summary>
        public string shipper_postal { get; set; }
        /// <summary>Shipper country。</summary>
        public string shipper_country { get; set; }
        /// <summary>Shipper contact。</summary>
        public string shipper_contact { get; set; }
        /// <summary>Shipper email。</summary>
        public string shipper_email { get; set; }
        /// <summary>Shipper phone。</summary>
        public string shipper_phone { get; set; }
        /// <summary>Shipper fax。</summary>
        public string shipper_fax { get; set; }
        /// <summary>Shipper contact description。</summary>
        public string shipper_contact_desc { get; set; }
        /// <summary>Consignee code。</summary>
        public string consignee_code { get; set; }
        /// <summary>Consignee name。</summary>
        public string consignee_name { get; set; }
        /// <summary>Consignee name description。</summary>
        public string consignee_name_desc { get; set; }
        /// <summary>Consignee address description。</summary>
        public string consignee_address_desc { get; set; }
        /// <summary>Consignee address 1。</summary>
        public string consignee_address1 { get; set; }
        /// <summary>Consignee address 2。</summary>
        public string consignee_address2 { get; set; }
        /// <summary>Consignee address 3。</summary>
        public string consignee_address3 { get; set; }
        /// <summary>Consignee city。</summary>
        public string consignee_city { get; set; }
        /// <summary>Consignee state。</summary>
        public string consignee_state { get; set; }
        /// <summary>Consignee postal。</summary>
        public string consignee_postal { get; set; }
        /// <summary>Consignee country。</summary>
        public string consignee_country { get; set; }
        /// <summary>Consignee contact。</summary>
        public string consignee_contact { get; set; }
        /// <summary>Consignee email。</summary>
        public string consignee_email { get; set; }
        /// <summary>Consignee phone。</summary>
        public string consignee_phone { get; set; }
        /// <summary>Consignee fax。</summary>
        public string consignee_fax { get; set; }
        /// <summary>Consignee contact description。</summary>
        public string consignee_contact_desc { get; set; }
        /// <summary>Notify party 1 address description。</summary>
        public string np1_address_desc { get; set; }
        /// <summary>Notify party 1 code。</summary>
        public string np1_code { get; set; }
        /// <summary>Notify party 1 name。</summary>
        public string np1_name { get; set; }
        /// <summary>Notify party 1 address 1。</summary>
        public string np1_address1 { get; set; }
        /// <summary>Notify party 1 address 2。</summary>
        public string np1_address2 { get; set; }
        /// <summary>Notify party 1 address 3。</summary>
        public string np1_address3 { get; set; }
        /// <summary>Notify party 1 city。</summary>
        public string np1_city { get; set; }
        /// <summary>Notify party 1 state。</summary>
        public string np1_state { get; set; }
        /// <summary>Notify party 1 postal。</summary>
        public string np1_postal { get; set; }
        /// <summary>Notify party 1 country。</summary>
        public string np1_country { get; set; }
        /// <summary>Notify party 1 contact。</summary>
        public string np1_contact { get; set; }
        /// <summary>Notify party 1 email。</summary>
        public string np1_email { get; set; }
        /// <summary>Notify party 1 phone。</summary>
        public string np1_phone { get; set; }
        /// <summary>Notify party 1 fax。</summary>
        public string np1_fax { get; set; }
        /// <summary>Notify party 2 address description。</summary>
        public string np2_address_desc { get; set; }
        /// <summary>Notify party 2 code。</summary>
        public string np2_code { get; set; }
        /// <summary>Notify party 2 name。</summary>
        public string np2_name { get; set; }
        /// <summary>Notify party 2 address 1。</summary>
        public string np2_address1 { get; set; }
        /// <summary>Notify party 2 address 2。</summary>
        public string np2_address2 { get; set; }
        /// <summary>Notify party 2 address 3。</summary>
        public string np2_address3 { get; set; }
        /// <summary>Notify party 2 city。</summary>
        public string np2_city { get; set; }
        /// <summary>Notify party 2 state。</summary>
        public string np2_state { get; set; }
        /// <summary>Notify party 2 postal。</summary>
        public string np2_postal { get; set; }
        /// <summary>Notify party 2 country。</summary>
        public string np2_country { get; set; }
        /// <summary>Notify party 2 contact。</summary>
        public string np2_contact { get; set; }
        /// <summary>Notify party 2 email。</summary>
        public string np2_email { get; set; }
        /// <summary>Notify party 2 phone。</summary>
        public string np2_phone { get; set; }
        /// <summary>Notify party 2 fax。</summary>
        public string np2_fax { get; set; }
        /// <summary>Delivery agent name description。</summary>
        public string delivery_agent_name_desc { get; set; }
        /// <summary>Delivery agent address description。</summary>
        public string delivery_agent_address_desc { get; set; }
        /// <summary>Delivery agent code。</summary>
        public string delivery_agent_code { get; set; }
        /// <summary>Delivery agent name。</summary>
        public string delivery_agent_name { get; set; }
        /// <summary>Delivery agent address 1。</summary>
        public string delivery_agent_address1 { get; set; }
        /// <summary>Delivery agent address 2。</summary>
        public string delivery_agent_address2 { get; set; }
        /// <summary>Delivery agent address 3。</summary>
        public string delivery_agent_address3 { get; set; }
        /// <summary>Delivery agent city。</summary>
        public string delivery_agent_city { get; set; }
        /// <summary>Delivery agent state。</summary>
        public string delivery_agent_state { get; set; }
        /// <summary>Delivery agent postal。</summary>
        public string delivery_agent_postal { get; set; }
        /// <summary>Delivery agent country。</summary>
        public string delivery_agent_country { get; set; }
        /// <summary>Delivery agent contact。</summary>
        public string delivery_agent_contact { get; set; }
        /// <summary>Delivery agent email。</summary>
        public string delivery_agent_email { get; set; }
        /// <summary>Delivery agent phone。</summary>
        public string delivery_agent_phone { get; set; }
        /// <summary>Delivery agent fax。</summary>
        public string delivery_agent_fax { get; set; }
        /// <summary>Origin code。</summary>
        public string origin_code { get; set; }
        /// <summary>Origin name。</summary>
        public string origin_name { get; set; }
        /// <summary>Destination code。</summary>
        public string destination_code { get; set; }
        /// <summary>Destination name。</summary>
        public string destination_name { get; set; }
        /// <summary>Place of receipt。</summary>
        public string place_of_receipt { get; set; }
        /// <summary>Place of receipt name。</summary>
        public string place_of_receipt_name { get; set; }
        /// <summary>Port of loading。</summary>
        public string port_of_loading { get; set; }
        /// <summary>Port of loading name。</summary>
        public string port_of_loading_name { get; set; }
        /// <summary>Port of discharge。</summary>
        public string port_of_discharge { get; set; }
        /// <summary>Port of discharge name。</summary>
        public string port_of_discharge_name { get; set; }
        /// <summary>Place of delivery。</summary>
        public string place_of_delivery { get; set; }
        /// <summary>Place of delivery name。</summary>
        public string place_of_delivery_name { get; set; }
        /// <summary>Vessel name。</summary>
        public string vessel_name { get; set; }
        /// <summary>Voyage number。</summary>
        public string voyage_number { get; set; }
        /// <summary>Flight number。</summary>
        public string flight_number { get; set; }
        /// <summary>Freight terms。</summary>
        public string freight_terms { get; set; }
        /// <summary>Inco terms。</summary>
        public string inco_terms { get; set; }
        /// <summary>IATA code。</summary>
        public string iata_code { get; set; }
        /// <summary>Account number。</summary>
        public string account_no { get; set; }
        /// <summary>Reference number。</summary>
        public string ref_no { get; set; }
        /// <summary>SCI。</summary>
        public string sci { get; set; }
        /// <summary>DV carriage。</summary>
        public string dv_carriage { get; set; }
        /// <summary>DV customs。</summary>
        public string dv_customs { get; set; }
        /// <summary>Number of copy。</summary>
        public string number_of_copy { get; set; }
        /// <summary>Number of original。</summary>
        public int? number_of_original { get; set; }
        /// <summary>Rated flag。</summary>
        public string is_rated { get; set; }
        /// <summary>Agreed flag。</summary>
        public string is_agreed { get; set; }
        /// <summary>Place of issue。</summary>
        public string place_of_issue { get; set; }
        /// <summary>Place of issue name。</summary>
        public string place_of_issue_name { get; set; }
        /// <summary>Issue date。</summary>
        public string issue_date { get; set; }
        /// <summary>Pay at。</summary>
        public string pay_at { get; set; }
        /// <summary>Goods description。</summary>
        public string goods_description { get; set; }
        /// <summary>Marks and numbers。</summary>
        public string marks_nos { get; set; }
        /// <summary>Number of package description。</summary>
        public string no_of_package_desc { get; set; }
        /// <summary>Gross weight description。</summary>
        public string gross_weight_desc { get; set; }
        /// <summary>CBM description。</summary>
        public string cbm_desc { get; set; }
        /// <summary>Cargo value currency。</summary>
        public string cargo_value_currency { get; set; }
        /// <summary>Cargo value。</summary>
        public string cargo_value { get; set; }
        /// <summary>Additional value。</summary>
        public string additional_value { get; set; }
        /// <summary>Additional value currency。</summary>
        public string additional_value_currency { get; set; }
        /// <summary>Remarks。</summary>
        public string remarks { get; set; }
        /// <summary>Service level。</summary>
        public string service_level { get; set; }
        /// <summary>Delivery mode。</summary>
        public string delivery_mode { get; set; }
        /// <summary>ETA。</summary>
        public string eta { get; set; }
        /// <summary>ETD。</summary>
        public string etd { get; set; }
        /// <summary>On board date。</summary>
        public string on_board_date { get; set; }
        /// <summary>Wooden flag。</summary>
        public string wooden { get; set; }
        /// <summary>Wooden description。</summary>
        public string wooden_desc { get; set; }
        /// <summary>Say total。</summary>
        public string say_total { get; set; }
        /// <summary>As agent option。</summary>
        public string as_agent_option { get; set; }
        /// <summary>As agent detail。</summary>
        public string as_agent_detail { get; set; }
        /// <summary>Shipper load and count flag。</summary>
        public string shipper_load_and_count { get; set; }
        /// <summary>FCR date type。</summary>
        public string fcr_date_type { get; set; }
        /// <summary>FCR date。</summary>
        public string fcr_date { get; set; }
        /// <summary>Charge line description。</summary>
        public string charge_line_desc { get; set; }
        /// <summary>Default template code。</summary>
        public string default_template_code { get; set; }
    }
}
