using Facade;
using Dapper;
using SjcEBooking.Application.Shipment.Dto;
using SjcEBooking.DomainService.Share.App;
using System;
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
        /// 单独保存 doc_data 时允许写入的业务字段白名单。
        /// </summary>
        internal static readonly string[] SaveDocDataFields =
        {
            "housebill_number", "masterbill_number", "bill_type",
            "shipper_code", "shipper_name", "shipper_name_desc", "shipper_address1", "shipper_address2", "shipper_address3", "shipper_address_desc",
            "shipper_city", "shipper_state", "shipper_postal", "shipper_country", "shipper_contact", "shipper_email", "shipper_phone", "shipper_fax", "shipper_contact_desc",
            "consignee_code", "consignee_name", "consignee_name_desc", "consignee_address_desc", "consignee_address1", "consignee_address2", "consignee_address3",
            "consignee_city", "consignee_state", "consignee_postal", "consignee_country", "consignee_contact", "consignee_email", "consignee_phone", "consignee_fax", "consignee_contact_desc",
            "np1_address_desc", "np1_code", "np1_name", "np1_address1", "np1_address2", "np1_address3", "np1_city", "np1_state", "np1_postal", "np1_country", "np1_contact", "np1_email", "np1_phone", "np1_fax",
            "np2_address_desc", "np2_code", "np2_name", "np2_address1", "np2_address2", "np2_address3", "np2_city", "np2_state", "np2_postal", "np2_country", "np2_contact", "np2_email", "np2_phone", "np2_fax",
            "delivery_agent_name_desc", "delivery_agent_address_desc", "delivery_agent_code", "delivery_agent_name", "delivery_agent_address1", "delivery_agent_address2", "delivery_agent_address3",
            "delivery_agent_city", "delivery_agent_state", "delivery_agent_postal", "delivery_agent_country", "delivery_agent_contact", "delivery_agent_email", "delivery_agent_phone", "delivery_agent_fax",
            "origin_code", "origin_name", "destination_code", "destination_name", "place_of_receipt", "place_of_receipt_name",
            "port_of_loading", "port_of_loading_name", "port_of_discharge", "port_of_discharge_name", "place_of_delivery", "place_of_delivery_name",
            "vessel_name", "voyage_number", "flight_number", "freight_terms", "inco_terms", "iata_code", "account_no", "ref_no", "sci", "dv_carriage", "dv_customs",
            "number_of_copy", "number_of_original", "is_rated", "is_agreed", "place_of_issue", "place_of_issue_name", "issue_date", "pay_at",
            "goods_description", "marks_nos", "no_of_package_desc", "gross_weight_desc", "cbm_desc", "cargo_value_currency", "cargo_value", "additional_value", "additional_value_currency",
            "remarks", "service_level", "delivery_mode", "eta", "etd", "on_board_date", "wooden", "wooden_desc", "say_total", "as_agent_option", "as_agent_detail",
            "shipper_load_and_count", "fcr_date_type", "fcr_date", "charge_line_desc", "default_template_code",
        };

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
        /// 删除 Switch Bill 单证数据的 SQL，非 SBL 视为原单或普通单证，禁止删除。
        /// </summary>
        internal static string DeleteDocDataSql => @"
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @shipmentPk NVARCHAR(36);
DECLARE @billType NVARCHAR(200);

SELECT TOP (1)
    @shipmentPk = related_key,
    @billType = bill_type
FROM job_doc_data WITH (UPDLOCK, HOLDLOCK)
WHERE pk = @doc_data_pk
  AND parent_table = 'SHP';

IF @shipmentPk IS NULL
BEGIN
    THROW 51001, 'Shipment doc data not found.', 1;
END;

IF ISNULL(@billType, '') <> 'SBL'
BEGIN
    THROW 51002, 'Original shipment doc data can not be deleted.', 1;
END;

DELETE FROM job_doc_data
WHERE pk = @doc_data_pk
  AND parent_table = 'SHP'
  AND bill_type = 'SBL';

COMMIT TRANSACTION;

SELECT
    @doc_data_pk AS doc_data_pk,
    @shipmentPk AS shipment_pk,
    'SBL' AS bill_type,
    CAST(1 AS BIT) AS deleted;
";

        /// <summary>
        /// 构建单条更新 Shipment 单证数据的 SQL，只允许按 doc_data_pk 更新已有单证。
        /// </summary>
        /// <returns>单证数据更新 SQL。</returns>
        internal static string BuildSaveDocDataSql()
        {
            var updateSetClause = string.Join($",{Environment.NewLine}", SaveDocDataFields.Select(x => $"        {x} = @{x}"));

            return $@"
SET XACT_ABORT ON;

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM shp_shipment WITH (UPDLOCK, HOLDLOCK) WHERE pk = @shipment_pk AND shp_is_cancelled = 0)
BEGIN
    THROW 51003, 'Shipment not found.', 1;
END;

IF NOT EXISTS (
    SELECT 1
    FROM job_doc_data WITH (UPDLOCK, HOLDLOCK)
    WHERE pk = @doc_data_pk
      AND parent_table = 'SHP'
      AND related_key = @shipment_pk
)
BEGIN
    THROW 51004, 'Shipment doc data not found.', 1;
END;

UPDATE job_doc_data
SET
{updateSetClause}
WHERE pk = @doc_data_pk
  AND parent_table = 'SHP'
  AND related_key = @shipment_pk;

COMMIT TRANSACTION;

SELECT
    @doc_data_pk AS doc_data_pk,
    @shipment_pk AS shipment_pk,
    @bill_type AS bill_type,
    CAST(1 AS BIT) AS updated;
";
        }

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

        /// <summary>
        /// 删除单条 Switch Bill 单证数据，原单单证数据不允许删除。
        /// </summary>
        /// <param name="input">单证数据主键。</param>
        /// <returns>删除结果。</returns>
        public async Task<ShipmentDeleteDocDataOutput> DeleteDocData(ShipmentDeleteDocDataInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.doc_data_pk))
            {
                throw new AppException("doc_data_pk is required.");
            }

            var docDataPk = input.doc_data_pk.Trim();
            var result = await _appSqlServerRepository.QueryAsync<ShipmentDeleteDocDataOutput>(DeleteDocDataSql, new { doc_data_pk = docDataPk });

            return result.FirstOrDefault() ?? throw new AppException("Shipment doc data delete failed.");
        }

        /// <summary>
        /// 单独更新 Shipment 单条单证数据，不删除同票其他单证数据，也不新增单证数据。
        /// </summary>
        /// <param name="input">单证数据。</param>
        /// <returns>更新结果。</returns>
        public async Task<ShipmentSaveDocDataOutput> SaveDocData(ShipmentSaveDocDataInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.shipment_pk))
            {
                throw new AppException("shipment_pk is required.");
            }

            if (string.IsNullOrWhiteSpace(input.doc_data_pk))
            {
                throw new AppException("doc_data_pk is required.");
            }

            var shipmentPk = input.shipment_pk.Trim();
            var docDataPk = input.doc_data_pk.Trim();
            input.bill_type = string.IsNullOrWhiteSpace(input.bill_type) ? null : input.bill_type.Trim();

            var parameters = new DynamicParameters();
            parameters.Add("shipment_pk", shipmentPk);
            parameters.Add("doc_data_pk", docDataPk);

            foreach (var field in SaveDocDataFields)
            {
                parameters.Add(field, typeof(ShipmentSaveDocDataInput).GetProperty(field)?.GetValue(input));
            }

            var result = await _appSqlServerRepository.QueryAsync<ShipmentSaveDocDataOutput>(BuildSaveDocDataSql(), parameters);

            return result.FirstOrDefault() ?? throw new AppException("Shipment doc data update failed.");
        }
    }
}
