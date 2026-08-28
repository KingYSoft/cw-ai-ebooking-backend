using Facade;
using SjcEBooking.Application.Shipment.Dto;
using SjcEBooking.DomainService.Share.App;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Shipment
{
    /// <summary>
    /// Shipment Switch Bill 应用服务实现。
    /// </summary>
    public class ShipmentSwitchBillApplication : SjcEBookingApplicationBase, IShipmentSwitchBillApplication
    {
        private readonly IAppSqlServerRepository _appSqlServerRepository;

        /// <summary>
        /// 创建 Switch Bill 的 SQL，显式列出复制字段，避免误复制 Shipper 与 Consignee 信息。
        /// </summary>
        internal static string SwitchBillSql => @"
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @existingPk NVARCHAR(36);
DECLARE @sourceId BIGINT;
DECLARE @created BIT = 0;

SELECT TOP (1)
    @existingPk = pk
FROM job_doc_data WITH (UPDLOCK, HOLDLOCK)
WHERE parent_table = 'SHP'
  AND related_key = @shipment_pk
  AND bill_type = 'SBL'
ORDER BY CreationTime DESC, Id DESC;

IF @existingPk IS NULL
BEGIN
    SELECT TOP (1)
        @sourceId = Id
    FROM job_doc_data WITH (UPDLOCK, HOLDLOCK)
    WHERE parent_table = 'SHP'
      AND related_key = @shipment_pk
      AND ISNULL(bill_type, '') <> 'SBL'
    ORDER BY
      CASE WHEN ISNULL(bill_type, '') = '' THEN 0 ELSE 1 END,
      CreationTime DESC,
      Id DESC;

    IF @sourceId IS NULL
    BEGIN
        THROW 51000, 'Original shipment doc data not found.', 1;
    END;

    SET @existingPk = CONVERT(NVARCHAR(36), NEWID());
    SET @created = 1;

    INSERT INTO job_doc_data
    (
        pk,
        parent_table,
        related_key,
        bill_type,
        housebill_number,
        masterbill_number,
        np1_address_desc,
        np1_code,
        np1_name,
        np1_address1,
        np1_address2,
        np1_address3,
        np1_city,
        np1_state,
        np1_postal,
        np1_country,
        np1_contact,
        np1_email,
        np1_phone,
        np1_fax,
        np2_address_desc,
        np2_code,
        np2_name,
        np2_address1,
        np2_address2,
        np2_address3,
        np2_city,
        np2_state,
        np2_postal,
        np2_country,
        np2_contact,
        np2_email,
        np2_phone,
        np2_fax,
        delivery_agent_name_desc,
        delivery_agent_address_desc,
        delivery_agent_code,
        delivery_agent_name,
        delivery_agent_address1,
        delivery_agent_address2,
        delivery_agent_address3,
        delivery_agent_city,
        delivery_agent_state,
        delivery_agent_postal,
        delivery_agent_country,
        delivery_agent_contact,
        delivery_agent_email,
        delivery_agent_phone,
        delivery_agent_fax,
        origin_code,
        origin_name,
        destination_code,
        destination_name,
        place_of_receipt,
        place_of_receipt_name,
        port_of_loading,
        port_of_loading_name,
        port_of_discharge,
        port_of_discharge_name,
        place_of_delivery,
        place_of_delivery_name,
        vessel_name,
        voyage_number,
        flight_number,
        freight_terms,
        inco_terms,
        iata_code,
        account_no,
        ref_no,
        sci,
        dv_carriage,
        dv_customs,
        number_of_copy,
        number_of_original,
        is_rated,
        is_agreed,
        place_of_issue,
        place_of_issue_name,
        issue_date,
        pay_at,
        goods_description,
        marks_nos,
        no_of_package_desc,
        gross_weight_desc,
        cbm_desc,
        cargo_value_currency,
        cargo_value,
        additional_value,
        additional_value_currency,
        remarks,
        service_level,
        delivery_mode,
        eta,
        etd,
        on_board_date,
        wooden,
        wooden_desc,
        say_total,
        as_agent_option,
        as_agent_detail,
        shipper_load_and_count,
        fcr_date_type,
        fcr_date,
        charge_line_desc,
        default_template_code
    )
    SELECT
        @existingPk,
        'SHP',
        @shipment_pk,
        'SBL',
        housebill_number,
        masterbill_number,
        np1_address_desc,
        np1_code,
        np1_name,
        np1_address1,
        np1_address2,
        np1_address3,
        np1_city,
        np1_state,
        np1_postal,
        np1_country,
        np1_contact,
        np1_email,
        np1_phone,
        np1_fax,
        np2_address_desc,
        np2_code,
        np2_name,
        np2_address1,
        np2_address2,
        np2_address3,
        np2_city,
        np2_state,
        np2_postal,
        np2_country,
        np2_contact,
        np2_email,
        np2_phone,
        np2_fax,
        delivery_agent_name_desc,
        delivery_agent_address_desc,
        delivery_agent_code,
        delivery_agent_name,
        delivery_agent_address1,
        delivery_agent_address2,
        delivery_agent_address3,
        delivery_agent_city,
        delivery_agent_state,
        delivery_agent_postal,
        delivery_agent_country,
        delivery_agent_contact,
        delivery_agent_email,
        delivery_agent_phone,
        delivery_agent_fax,
        origin_code,
        origin_name,
        destination_code,
        destination_name,
        place_of_receipt,
        place_of_receipt_name,
        port_of_loading,
        port_of_loading_name,
        port_of_discharge,
        port_of_discharge_name,
        place_of_delivery,
        place_of_delivery_name,
        vessel_name,
        voyage_number,
        flight_number,
        freight_terms,
        inco_terms,
        iata_code,
        account_no,
        ref_no,
        sci,
        dv_carriage,
        dv_customs,
        number_of_copy,
        number_of_original,
        is_rated,
        is_agreed,
        place_of_issue,
        place_of_issue_name,
        issue_date,
        pay_at,
        goods_description,
        marks_nos,
        no_of_package_desc,
        gross_weight_desc,
        cbm_desc,
        cargo_value_currency,
        cargo_value,
        additional_value,
        additional_value_currency,
        remarks,
        service_level,
        delivery_mode,
        eta,
        etd,
        on_board_date,
        wooden,
        wooden_desc,
        say_total,
        as_agent_option,
        as_agent_detail,
        shipper_load_and_count,
        fcr_date_type,
        fcr_date,
        charge_line_desc,
        default_template_code
    FROM job_doc_data
    WHERE Id = @sourceId;
END;

COMMIT TRANSACTION;

SELECT
    @existingPk AS pk,
    @shipment_pk AS shipment_pk,
    'SBL' AS bill_type,
    CAST(@created AS BIT) AS created;
";

        /// <summary>
        /// 初始化 <see cref="ShipmentSwitchBillApplication"/> 的新实例。
        /// </summary>
        /// <param name="appSqlServerRepository">SQL Server Dapper 仓储。</param>
        public ShipmentSwitchBillApplication(IAppSqlServerRepository appSqlServerRepository)
        {
            _appSqlServerRepository = appSqlServerRepository;
        }

        /// <summary>
        /// 基于原分单创建一条 SBL 单证数据，不复制 Shipper 与 Consignee 信息。
        /// </summary>
        /// <param name="input">Shipment 主键。</param>
        /// <returns>Switch Bill 单证数据主键。</returns>
        public async Task<ShipmentSwitchBillOutput> SwitchBill(ShipmentSwitchBillInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.shipment_pk))
            {
                throw new AppException("shipment_pk is required.");
            }

            var shipmentPk = input.shipment_pk.Trim();
            var result = await _appSqlServerRepository.QueryAsync<ShipmentSwitchBillOutput>(SwitchBillSql, new { shipment_pk = shipmentPk });

            return result.FirstOrDefault() ?? throw new AppException("Switch Bill create failed.");
        }
    }
}
