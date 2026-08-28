using SjcEBooking.Application.Shipment;
using Shouldly;
using System;
using System.Text.RegularExpressions;
using Xunit;

namespace SjcEBooking.Tests.Shipment
{
    public class ShipmentSwitchBillApplication_Tests
    {
        [Fact]
        public void SwitchBillSql_Should_Create_Sbl_With_Transaction_And_Locks()
        {
            var sql = ShipmentSwitchBillApplication.SwitchBillSql;

            sql.ShouldContain("BEGIN TRANSACTION");
            sql.ShouldContain("COMMIT TRANSACTION");
            sql.ShouldContain("WITH (UPDLOCK, HOLDLOCK)");
            sql.ShouldContain("AND bill_type = 'SBL'");
            sql.ShouldContain("'SBL' AS bill_type");
            sql.ShouldContain("CAST(@created AS BIT) AS created");
        }

        [Fact]
        public void SwitchBillSql_Should_Copy_Document_Fields_But_Not_Shipper_Or_Consignee_Party_Fields()
        {
            var insertColumns = GetInsertColumns(ShipmentSwitchBillApplication.SwitchBillSql);

            insertColumns.ShouldContain("bill_type");
            insertColumns.ShouldContain("housebill_number");
            insertColumns.ShouldContain("masterbill_number");
            insertColumns.ShouldContain("goods_description");
            insertColumns.ShouldContain("marks_nos");
            insertColumns.ShouldContain("shipper_load_and_count");

            insertColumns.ShouldNotContain("shipper_code");
            insertColumns.ShouldNotContain("shipper_name");
            insertColumns.ShouldNotContain("shipper_address1");
            insertColumns.ShouldNotContain("shipper_address2");
            insertColumns.ShouldNotContain("shipper_address3");
            insertColumns.ShouldNotContain("shipper_address_desc");
            insertColumns.ShouldNotContain("shipper_contact");
            insertColumns.ShouldNotContain("shipper_email");
            insertColumns.ShouldNotContain("shipper_phone");
            insertColumns.ShouldNotContain("shipper_fax");

            insertColumns.ShouldNotContain("consignee_code");
            insertColumns.ShouldNotContain("consignee_name");
            insertColumns.ShouldNotContain("consignee_address1");
            insertColumns.ShouldNotContain("consignee_address2");
            insertColumns.ShouldNotContain("consignee_address3");
            insertColumns.ShouldNotContain("consignee_address_desc");
            insertColumns.ShouldNotContain("consignee_contact");
            insertColumns.ShouldNotContain("consignee_email");
            insertColumns.ShouldNotContain("consignee_phone");
            insertColumns.ShouldNotContain("consignee_fax");
        }

        private static string[] GetInsertColumns(string sql)
        {
            var match = Regex.Match(
                sql,
                @"INSERT\s+INTO\s+job_doc_data\s*\((?<columns>.*?)\)\s*SELECT",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            match.Success.ShouldBeTrue();

            return match.Groups["columns"].Value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
    }
}
