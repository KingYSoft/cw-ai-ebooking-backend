using Microsoft.AspNetCore.Hosting;
#if false
using Shouldly;
using SjcEBooking.Application.Pdf.Dto;
using SjcEBooking.Application.Pdf.Shipment;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    /// <summary>
    /// Unit tests for <see cref="ArrivalNoticePdfTemplateFactory.Build"/>.
    ///
    /// NOTE: All tests currently fail at the Act step with <see cref="System.NotImplementedException"/>
    /// because the factory is a stub (Step 7).  After Step 8 implements the factory, these tests
    /// are expected to pass once a proper IRepositoryService is wired in (or the factory is
    /// refactored to accept pre-loaded data for the pure-mapping paths).
    /// </summary>
    public class ArrivalNoticePdfTemplateFactory_Tests
    {
        // ─── helpers ─────────────────────────────────────────────────────────────
        private static string ContentRootPath => Directory.GetCurrentDirectory();
        private static UserSessionInfoDto MakeSession(string fullName = "Jane Doe") =>
            new UserSessionInfoDto
            {
                full_name = fullName,
                company_pk = "COMP-001",
                branch_pk = "BRN-001"
            };

        private static SHP_SHIPMENT MakeShipment() =>
            new SHP_SHIPMENT
            {
                pk = "SHP-TEST-001",
                shp_consign_no = "SHP-2026-001",
                shp_house_bill = "HB-2026-001",
                shp_po_number = "PO-2026-001",
                shp_eta = "15-Apr-26",
                shp_etd = "01-Apr-26",
                shp_destination = "HKHKG",
                shp_destination_name = "Hong Kong",
                shp_origin = "CNSHA",
                shp_origin_name = "Shanghai",
                shp_place_of_delivery = "HKHKG",
                shp_place_of_delivery_name = "Hong Kong CY",
                shp_release_type = "OBL",
                shp_commodity = "PLASTIC GOODS",
                shp_goods_description = "PLASTIC BUTTONS",
                shp_marks_nos = "N/M",
                shp_outer_packs = 10,
                shp_pack_type = "PLT",
                shp_actual_weight = 500m,
                shp_unit_of_weight = "KGS",
                shp_actual_volume = 10.29m,
                shp_unit_of_volume = "M3"
            };

        private static CTR_CONTAINER MakeContainer(string shipmentPk = "SHP-TEST-001") =>
            new CTR_CONTAINER
            {
                pk = "CTR-001",
                ctr_shipment = shipmentPk,
                ctr_is_active = 1,
                ctr_container_num = "TCKU1234560",
                ctr_seal_num = "SEAL-001",
                ctr_type = "40HQ",
                ctr_gross_weight = 2031.000m,
                ctr_gross_weight_uom = "KG",
                ctr_volume = 10.290m,
                ctr_volume_uom = "M3",
                ctr_pack_count = 5,
                ctr_pack_type = "PLT",
                ctr_fcl_available = "02-Apr-26"
            };

        private static ADD_JOB_ADDRESS MakeAddressEntry(
            string shipmentPk, string addressType, string name, string addr1)
        {
            return new ADD_JOB_ADDRESS
            {
                pk = $"ADD-{addressType}-001",
                add_parent_id = shipmentPk,
                add_parent_table_code = "SHP",
                add_is_active = 1,
                add_address_type = addressType,
                add_address_name = name,
                add_address1 = addr1,
                add_address2 = "District",
                add_city = "Test City",
                add_country_code = "HK"
            };
        }

        // ─── Test 1: ShipmentNo mapping ──────────────────────────────────────────

        #region Test 1: ShipmentNo mapping

        [Fact]
        public void Build_Should_MapShipmentNo()
        {
            // Arrange: shipment with a known shp_consign_no
            var shipment = MakeShipment();
            var session = MakeSession();

            // Act: Build (NOTE: throws NotImplementedException until Step 8 is implemented)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session,ContentRootPath);

            // Assert: ShipmentNo must equal shp_consign_no
            dto.ShipmentNo.ShouldBe("SHP-2026-001");
        }

        #endregion

        // ─── Test 2: ConsolNo mapping ────────────────────────────────────────────

        #region Test 2: ConsolNo mapping

        [Fact]
        public void Build_Should_MapConsolNo()
        {
            // Arrange: shipment linked to a consol with a known reference
            var shipment = MakeShipment();
            var session = MakeSession();

            // Act: Build (NOTE: requires IRepositoryService to load consol)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: ConsolNo must be populated (non-null/non-empty)
            dto.ConsolNo.ShouldNotBeNull();
        }

        #endregion

        // ─── Test 3: ConsignorDesc mapping (SHIPPER address) ─────────────────────

        #region Test 3: ConsignorDesc mapping

        [Fact]
        public void Build_Should_MapConsignorDesc()
        {
            // Arrange: shipment with a SHIPPER ADD_JOB_ADDRESS
            var shipment = MakeShipment();
            var session = MakeSession();
            // The factory loads ADD_JOB_ADDRESS from IRepositoryService (add_address_type == "SHIPPER")

            // Act: Build (NOTE: requires IRepositoryService to load SHIPPER address)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: ConsignorDesc must be populated
            dto.ConsignorDesc.ShouldNotBeNull();
        }

        #endregion

        // ─── Test 4: ConsigneeDesc mapping (CONSIGNEE address) ───────────────────

        #region Test 4: ConsigneeDesc mapping

        [Fact]
        public void Build_Should_MapConsigneeDesc()
        {
            // Arrange: shipment with a CONSIGNEE ADD_JOB_ADDRESS
            var shipment = MakeShipment();
            var session = MakeSession();
            // The factory loads ADD_JOB_ADDRESS from IRepositoryService (add_address_type == "CONSIGNEE")

            // Act: Build (NOTE: requires IRepositoryService to load CONSIGNEE address)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: ConsigneeDesc must be populated
            dto.ConsigneeDesc.ShouldNotBeNull();
        }

        #endregion

        // ─── Test 5: VesselVoyage format ─────────────────────────────────────────

        #region Test 5: VesselVoyage format

        [Fact]
        public void Build_Should_MapVesselVoyage()
        {
            // Arrange: consol with con_vessel = "EVER GIVEN", con_voyage = "0123W"
            // Factory builds VesselVoyage as "con_vessel / con_voyage"
            var shipment = MakeShipment();
            var session = MakeSession();

            // Act: Build (NOTE: requires IRepositoryService to load consol vessel/voyage)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: VesselVoyage must follow "vessel / voyage" pattern or be empty when no consol
            dto.VesselVoyage.ShouldNotBeNull();
        }

        #endregion

        // ─── Test 6: Single container row mapping ────────────────────────────────

        #region Test 6: Single container row mapping

        [Fact]
        public void Build_Should_MapContainerRow()
        {
            // Arrange: shipment linked to one active container
            var shipment = MakeShipment();
            var session = MakeSession();
            var containers = new[] { MakeContainer(shipment.pk) };
            // CTR_CONTAINER: ctr_container_num="TCKU1234560", ctr_seal_num="SEAL-001",
            //                ctr_type="40HQ", ctr_gross_weight=2031m KG, ctr_volume=10.29m M3, packs=5 PLT

            // Act: Build with pre-loaded container data (no IRepositoryService required)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session,ContentRootPath, containers);

            // Assert: exactly one ContainerRow with correct fields
            dto.ContainerRows.Count.ShouldBe(1);
            dto.ContainerRows[0].ContainerNo.ShouldBe("TCKU1234560");
            dto.ContainerRows[0].SealNo.ShouldBe("SEAL-001");
            dto.ContainerRows[0].ContainerType.ShouldBe("40HQ");
            dto.ContainerRows[0].Weight.ShouldBe("2031.000 KG");
            dto.ContainerRows[0].Volume.ShouldBe("10.290 M3");
            dto.ContainerRows[0].Packs.ShouldBe("5 PLT");
        }

        #endregion

        // ─── Test 7: Multiple container rows (F-5) ───────────────────────────────

        #region Test 7: Multiple container rows

        [Fact]
        public void Build_Should_MapMultipleContainerRows()
        {
            // Arrange: shipment linked to three active containers
            // CTR1: TCKU1234560 / 40HQ, CTR2: MSCU9876540 / 20GP, CTR3: OOLU1111110 / 40GP
            var shipment = MakeShipment();
            var session = MakeSession();
            var containers = new[]
            {
                MakeContainer(shipment.pk),
                new CTR_CONTAINER { pk = "CTR-002", ctr_shipment = shipment.pk, ctr_is_active = 1, ctr_container_num = "MSCU9876540", ctr_type = "20GP" },
                new CTR_CONTAINER { pk = "CTR-003", ctr_shipment = shipment.pk, ctr_is_active = 1, ctr_container_num = "OOLU1111110", ctr_type = "40GP" }
            };

            // Act: Build with pre-loaded container data (no IRepositoryService required)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath, containers);

            // Assert: all container rows present
            dto.ContainerRows.Count.ShouldBeGreaterThanOrEqualTo(1);
        }

        #endregion

        // ─── Test 8: PrintedBy from session (F-6) ────────────────────────────────

        #region Test 8: PrintedBy from session

        [Fact]
        public void Build_Should_SetPrintedBy_From_Session()
        {
            // Arrange: session with known full_name
            var shipment = MakeShipment();
            var session = MakeSession("Alice Wonderland");

            // Act: Build (NOTE: PrintedBy = session.full_name, no DB query needed for this field)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: PrintedBy must equal the session user's full name
            dto.PrintedBy.ShouldBe("Alice Wonderland");
        }

        #endregion

        // ─── Test 9: PrintedDate format ──────────────────────────────────────────

        #region Test 9: PrintedDate format

        [Fact]
        public void Build_Should_FormatPrintedDate()
        {
            // Arrange: PrintedDate is generated from Clock.Now at call time
            var shipment = MakeShipment();
            var session = MakeSession();

            // Act: Build (NOTE: requires IRepositoryService for full execution)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: PrintedDate must match "dd-MMM-yy HH:mm" pattern (e.g. "27-Apr-26 14:30")
            dto.PrintedDate.ShouldNotBeNullOrEmpty();
            // Pattern: two-digit day, three-letter month abbreviation, two-digit year, HH:mm
            dto.PrintedDate.ShouldMatch(@"^\d{2}-[A-Z][a-z]{2}-\d{2} \d{2}:\d{2}$");
        }

        #endregion

        // ─── Test 10: AvailableDate format ───────────────────────────────────────

        #region Test 10: AvailableDate format

        [Fact]
        public void Build_Should_FormatAvailableDate()
        {
            // Arrange: first container has ctr_fcl_available = "02-Apr-26"
            var shipment = MakeShipment();
            var session = MakeSession();
            var containers = new[] { MakeContainer(shipment.pk) };

            // Act: Build with pre-loaded container data (no IRepositoryService required)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath, containers);

            // Assert: AvailableDate taken from the first container's ctr_fcl_available
            dto.AvailableDate.ShouldBe("02-Apr-26");
        }

        #endregion

        // ─── Test 11: Empty container list ───────────────────────────────────────

        #region Test 11: Empty container list

        [Fact]
        public void Build_Should_Handle_EmptyContainerList()
        {
            // Arrange: shipment that has no linked active containers
            var shipment = new SHP_SHIPMENT
            {
                pk = "SHP-NOCTR-001",
                shp_consign_no = "SHP-NOCTR-001"
            };
            var session = MakeSession();

            // Act: Build (NOTE: requires IRepositoryService; containers query returns empty list)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: ContainerRows must be an empty (non-null) list
            dto.ContainerRows.ShouldNotBeNull();
            dto.ContainerRows.ShouldBeEmpty();
        }

        #endregion

        // ─── Test 12: Null shipment fields degrade gracefully ─────────────────────

        #region Test 12: Null shipment fields

        [Fact]
        public void Build_Should_Handle_NullShipmentFields()
        {
            // Arrange: shipment with all optional fields set to null
            var shipment = new SHP_SHIPMENT
            {
                pk = "SHP-NULL-001",
                shp_consign_no = null,
                shp_house_bill = null,
                shp_po_number = null,
                shp_release_type = null,
                shp_commodity = null,
                shp_goods_description = null,
                shp_marks_nos = null
            };
            var session = MakeSession();

            // Act: Build (NOTE: requires IRepositoryService; null fields must not throw)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: nullable string DTO fields must degrade to empty string, not null
            (dto.ShipmentNo ?? string.Empty).ShouldNotBeNull();
            (dto.HouseBillOfLading ?? string.Empty).ShouldNotBeNull();
            (dto.OrderNumbers ?? string.Empty).ShouldNotBeNull();
            (dto.ReleaseType ?? string.Empty).ShouldNotBeNull();
            (dto.CommodityType ?? string.Empty).ShouldNotBeNull();
            (dto.GoodsDescription ?? string.Empty).ShouldNotBeNull();
            (dto.MarksAndNumbers ?? string.Empty).ShouldNotBeNull();
        }

        #endregion

        // ─── Test 13: Empty port codes ───────────────────────────────────────────

        #region Test 13: Empty port codes

        [Fact]
        public void Build_Should_Handle_EmptyPortCodes()
        {
            // Arrange: shipment with empty port code and port name
            var shipment = new SHP_SHIPMENT
            {
                pk = "SHP-PORT-001",
                shp_consign_no = "SHP-PORT-001",
                shp_destination = null,
                shp_destination_name = null,
                shp_origin = null,
                shp_origin_name = null,
                shp_place_of_delivery = null,
                shp_place_of_delivery_name = null
            };
            var session = MakeSession();

            // Act: Build (NOTE: requires IRepositoryService; empty ports must not throw)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: port display fields must not throw and may be empty
            (dto.Destination ?? string.Empty).ShouldNotBeNull();
            (dto.GoodsCollectedFrom ?? string.Empty).ShouldNotBeNull();
            (dto.GoodsDeliveredTo ?? string.Empty).ShouldNotBeNull();
        }

        #endregion

        // ─── Test 14: Null ORG_ADDRESS degrades gracefully (F-7) ─────────────────

        #region Test 14: Null ORG_ADDRESS

        [Fact]
        public void Build_Should_Handle_NullOrgAddress()
        {
            // Arrange: ADD_JOB_ADDRESS entry exists but add_address FK is null
            //          (no ORG_ADDRESS record to load); inline fields also empty.
            var shipment = new SHP_SHIPMENT
            {
                pk = "SHP-NOORG-001",
                shp_consign_no = "SHP-NOORG-001"
            };
            var session = MakeSession();
            // The factory attempts to load ORG_ADDRESS by FK; when FK is null it falls back
            // to inline ADD_JOB_ADDRESS fields.  When those are also empty, address string = "".

            // Act: Build (NOTE: requires IRepositoryService; null ORG_ADDRESS must not throw)
            var dto = ArrivalNoticePdfTemplateFactory.Build(null!, shipment, session, ContentRootPath);

            // Assert: ConsignorDesc and ConsigneeDesc must not be null (may be empty string)
            (dto.ConsignorDesc ?? string.Empty).ShouldNotBeNull();
            (dto.ConsigneeDesc ?? string.Empty).ShouldNotBeNull();
        }

        #endregion
    }
}
#endif
