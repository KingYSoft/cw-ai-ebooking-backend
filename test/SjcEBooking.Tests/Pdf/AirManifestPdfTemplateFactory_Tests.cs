#if false
using Shouldly;
using SjcEBooking.Application.Pdf.Consol;
using SjcEBooking.Application.Pdf.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class AirManifestPdfTemplateFactory_Tests
    {
        private const string WoodPackingDeclarationText =
            "THIS SHIPMENT DOES NOT CONTAIN SOLID WOOD PACKING MATERIAL";

        #region Test 1: DocData fields mapping

        [Fact]
        public void BuildHawbRows_Should_Map_DocData_Fields_When_Available()
        {
            // Arrange: Shipment with fallback values + DocData with preferred values
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-001",
                    shp_house_bill = "FALLBACK-HB",
                    shp_goods_description = "FALLBACK GOODS",
                    shp_actual_weight = 140.0m,
                    shp_outer_packs = 10
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>
            {
                ["SHP-001"] = new JOB_DOC_DATA
                {
                    related_key = "SHP-001",
                    housebill_number = "SJCCH 2600955",
                    goods_description = "PLASTIC BUTTON",
                    shipper_address_desc = "SHIPPER CO\n123 STREET",
                    consignee_address_desc = "CONSIGNEE CO\n456 ROAD"
                }
            };

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows.Count.ShouldBe(1);
            rows[0].HawbNo.ShouldBe("SJCCH 2600955");
            rows[0].Commodity.ShouldBe("PLASTIC BUTTON");
            rows[0].ShipperNameAddress.ShouldBe("SHIPPER CO\n123 STREET");
            rows[0].ConsigneeNameAddress.ShouldBe("CONSIGNEE CO\n456 ROAD");
            rows[0].Packages.ShouldBe("10");
            rows[0].Weight.ShouldBe("140.0");
        }

        #endregion

        #region Test 2: Fallback to Shipment when DocData missing

        [Fact]
        public void BuildHawbRows_Should_Fallback_To_Shipment_Fields_When_DocData_Missing()
        {
            // Arrange: Shipment without matching DocData
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-002",
                    shp_house_bill = "SHP-HB-002",
                    shp_goods_description = "GARMENT ACCESSORIES",
                    shp_actual_weight = 75.5m,
                    shp_outer_packs = 5
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>(); // empty

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows.Count.ShouldBe(1);
            rows[0].HawbNo.ShouldBe("SHP-HB-002");
            rows[0].Commodity.ShouldBe("GARMENT ACCESSORIES");
            rows[0].Packages.ShouldBe("5");
            rows[0].Weight.ShouldBe("75.5");
        }

        #endregion

        #region Test 3: Wood packing declaration shown when wooden != "Y"

        [Fact]
        public void BuildHawbRows_Should_Show_WoodDeclaration_When_Wooden_Is_Not_Y()
        {
            // Arrange: DocData.wooden is null (not "Y")
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-003",
                    shp_house_bill = "HB-003",
                    shp_actual_weight = 50m,
                    shp_outer_packs = 3
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>
            {
                ["SHP-003"] = new JOB_DOC_DATA
                {
                    related_key = "SHP-003",
                    housebill_number = "HB-003",
                    wooden = null
                }
            };

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows[0].WoodPackingDeclaration.ShouldBe(WoodPackingDeclarationText);
        }

        #endregion

        #region Test 4: Wood packing declaration hidden when wooden == "Y"

        [Fact]
        public void BuildHawbRows_Should_Hide_WoodDeclaration_When_Wooden_Is_Y()
        {
            // Arrange: DocData.wooden is "Y" (has wood packing)
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-004",
                    shp_house_bill = "HB-004",
                    shp_actual_weight = 60m,
                    shp_outer_packs = 4
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>
            {
                ["SHP-004"] = new JOB_DOC_DATA
                {
                    related_key = "SHP-004",
                    housebill_number = "HB-004",
                    wooden = "Y"
                }
            };

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows[0].WoodPackingDeclaration.ShouldBeEmpty();
        }

        #endregion

        #region Test 5: Multiple shipments produce multiple HAWB rows

        [Fact]
        public void BuildHawbRows_Should_Handle_Multiple_Shipments()
        {
            // Arrange: 3 shipments with corresponding DocData
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT { pk = "SHP-A", shp_house_bill = "HB-A", shp_actual_weight = 100m, shp_outer_packs = 10 },
                new SHP_SHIPMENT { pk = "SHP-B", shp_house_bill = "HB-B", shp_actual_weight = 200m, shp_outer_packs = 20 },
                new SHP_SHIPMENT { pk = "SHP-C", shp_house_bill = "HB-C", shp_actual_weight = 300m, shp_outer_packs = 30 }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>
            {
                ["SHP-A"] = new JOB_DOC_DATA { related_key = "SHP-A", housebill_number = "DOC-A" },
                ["SHP-B"] = new JOB_DOC_DATA { related_key = "SHP-B", housebill_number = "DOC-B" },
                ["SHP-C"] = new JOB_DOC_DATA { related_key = "SHP-C", housebill_number = "DOC-C" }
            };

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows.Count.ShouldBe(3);
            rows[0].HawbNo.ShouldBe("DOC-A");
            rows[1].HawbNo.ShouldBe("DOC-B");
            rows[2].HawbNo.ShouldBe("DOC-C");
        }

        #endregion

        #region Test 6: Empty shipment list returns empty result

        [Fact]
        public void BuildHawbRows_Should_Return_Empty_For_No_Shipments()
        {
            // Arrange: no shipments
            var shipments = new List<SHP_SHIPMENT>();
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>();

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows.ShouldBeEmpty();
        }

        #endregion

        #region Test 7: Consignee TEL and EMAIL appended when not in address desc

        [Fact]
        public void BuildHawbRows_Should_Append_Consignee_Tel_Email_When_Not_In_AddressDesc()
        {
            // Arrange: consignee_address_desc does NOT contain phone/email
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-007",
                    shp_house_bill = "HB-007",
                    shp_actual_weight = 80m,
                    shp_outer_packs = 8
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>
            {
                ["SHP-007"] = new JOB_DOC_DATA
                {
                    related_key = "SHP-007",
                    housebill_number = "HB-007",
                    consignee_address_desc = "CONSIGNEE LTD\n789 AVENUE",
                    consignee_phone = "855-1275 1555",
                    consignee_email = "CONTACT@EXAMPLE.COM"
                }
            };

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows[0].ConsigneeNameAddress.ShouldContain("TEL: 855-1275 1555");
            rows[0].ConsigneeNameAddress.ShouldContain("EMAIL: CONTACT@EXAMPLE.COM");
        }

        #endregion

        #region Test 8: TEL not duplicated when already in address desc

        [Fact]
        public void BuildHawbRows_Should_Not_Duplicate_Consignee_Tel_When_Already_In_AddressDesc()
        {
            // Arrange: consignee_address_desc already contains the phone number
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-008",
                    shp_house_bill = "HB-008",
                    shp_actual_weight = 90m,
                    shp_outer_packs = 9
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>
            {
                ["SHP-008"] = new JOB_DOC_DATA
                {
                    related_key = "SHP-008",
                    housebill_number = "HB-008",
                    consignee_address_desc = "CONSIGNEE LTD\nTEL: 855-1275 1555",
                    consignee_phone = "855-1275 1555",
                    consignee_email = "INFO@SAMPLE.COM"
                }
            };

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert: TEL should NOT appear twice
            var occurrences = rows[0].ConsigneeNameAddress.Split("855-1275 1555").Length - 1;
            occurrences.ShouldBe(1);
            // EMAIL should still be appended since it's not in the address desc
            rows[0].ConsigneeNameAddress.ShouldContain("EMAIL: INFO@SAMPLE.COM");
        }

        #endregion

        #region Test 9: Null weight and packages produce empty strings

        [Fact]
        public void BuildHawbRows_Should_Handle_Null_Weight_And_Packages()
        {
            // Arrange: Shipment with null weight and null packs
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-009",
                    shp_house_bill = "HB-009",
                    shp_actual_weight = null,
                    shp_outer_packs = null,
                    shp_total_package_count = null
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>();

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert
            rows.Count.ShouldBe(1);
            rows[0].Weight.ShouldBeEmpty();
            rows[0].Packages.ShouldBeEmpty();
        }

        #endregion

        #region Test 10: OuterPacks takes priority over TotalPackageCount

        [Fact]
        public void BuildHawbRows_Should_Use_OuterPacks_Over_TotalPackageCount()
        {
            // Arrange: Both outer_packs and total_package_count are set
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-010",
                    shp_house_bill = "HB-010",
                    shp_actual_weight = 120m,
                    shp_outer_packs = 5,
                    shp_total_package_count = 10
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>();

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert: shp_outer_packs (5) takes priority over shp_total_package_count (10)
            rows[0].Packages.ShouldBe("5");
        }

        #endregion

        #region Test 11: TotalPackageCount fallback when OuterPacks is null

        [Fact]
        public void BuildHawbRows_Should_Fallback_To_TotalPackageCount_When_OuterPacks_Null()
        {
            // Arrange: shp_outer_packs is null, shp_total_package_count has value
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-011",
                    shp_house_bill = "HB-011",
                    shp_actual_weight = 55m,
                    shp_outer_packs = null,
                    shp_total_package_count = 12
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>();

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert: fallback to shp_total_package_count
            rows[0].Packages.ShouldBe("12");
        }

        #endregion

        #region Test 12: Wood declaration shown when DocData is completely absent

        [Fact]
        public void BuildHawbRows_Should_Show_WoodDeclaration_When_DocData_Is_Null()
        {
            // Arrange: No DocData at all for the shipment
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-012",
                    shp_house_bill = "HB-012",
                    shp_actual_weight = 30m,
                    shp_outer_packs = 2
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>(); // no entry for SHP-012

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert: docData is null, so wooden != "Y", declaration should show
            rows[0].WoodPackingDeclaration.ShouldBe(WoodPackingDeclarationText);
        }

        #endregion

        #region Test 13: Consignee display empty when DocData is null

        [Fact]
        public void BuildHawbRows_Should_Return_Empty_Consignee_When_DocData_Missing()
        {
            // Arrange: No DocData
            var shipments = new List<SHP_SHIPMENT>
            {
                new SHP_SHIPMENT
                {
                    pk = "SHP-013",
                    shp_house_bill = "HB-013",
                    shp_actual_weight = 40m,
                    shp_outer_packs = 3
                }
            };
            var docDataMap = new Dictionary<string, JOB_DOC_DATA>();

            // Act
            var rows = AirManifestPdfTemplateFactory.BuildHawbRows(shipments, docDataMap);

            // Assert: No DocData → empty consignee
            rows[0].ConsigneeNameAddress.ShouldBeEmpty();
            rows[0].ShipperNameAddress.ShouldBeEmpty();
        }

        #endregion

        #region Test 14: Build requires IRepositoryService (integration test boundary)

        [Fact]
        public void Build_Should_Throw_When_RepositoryService_Is_Null()
        {
            Assert.Throws<ArgumentNullException>(() =>
                AirManifestPdfTemplateFactory.Build(
                    null!,
                    new CON_CONSOL(),
                    new DomainService.Authorization.Session.Dto.UserSessionInfoDto(),
                    AppContext.BaseDirectory));
        }

        #endregion
    }
}
#endif
