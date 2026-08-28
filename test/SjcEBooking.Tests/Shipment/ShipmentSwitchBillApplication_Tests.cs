using SjcEBooking.Application.Shipment;
using SjcEBooking.Application.Shipment.Dto;
using Shouldly;
using System;
using System.ComponentModel.DataAnnotations;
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

        [Fact]
        public void DeleteDocDataSql_Should_Delete_Only_Sbl_By_Doc_Data_Pk()
        {
            var sql = ShipmentSwitchBillApplication.DeleteDocDataSql;

            sql.ShouldContain("BEGIN TRANSACTION");
            sql.ShouldContain("COMMIT TRANSACTION");
            sql.ShouldContain("WITH (UPDLOCK, HOLDLOCK)");
            sql.ShouldContain("Original shipment doc data can not be deleted.");
            sql.ShouldContain("IF ISNULL(@billType, '') <> 'SBL'");
            sql.ShouldContain("WHERE pk = @doc_data_pk");
            sql.ShouldContain("AND parent_table = 'SHP'");
            sql.ShouldContain("AND bill_type = 'SBL'");
            sql.ShouldNotContain("DELETE FROM job_doc_data\r\nWHERE related_key");
            sql.ShouldNotContain("DELETE FROM job_doc_data\r\nWHERE parent_table = 'SHP'");
        }

        [Fact]
        public void SaveDocDataFields_Should_Use_Whitelisted_Document_Data_Fields()
        {
            var fields = ShipmentSwitchBillApplication.SaveDocDataFields;

            fields.ShouldContain("housebill_number");
            fields.ShouldContain("masterbill_number");
            fields.ShouldContain("shipper_name");
            fields.ShouldContain("shipper_address1");
            fields.ShouldContain("consignee_name");
            fields.ShouldContain("consignee_address1");
            fields.ShouldContain("goods_description");
            fields.ShouldContain("marks_nos");
            fields.ShouldContain("shipper_load_and_count");

            fields.ShouldNotContain("Id");
            fields.ShouldNotContain("pk");
            fields.ShouldNotContain("parent_table");
            fields.ShouldNotContain("related_key");
            fields.ShouldNotContain("CreationTime");
            fields.ShouldNotContain("CreatorUserId");
            fields.ShouldNotContain("LastModificationTime");
            fields.ShouldNotContain("LastModifierUserId");
            fields.ShouldNotContain("create_user");
            fields.ShouldNotContain("last_modify_user");
        }

        [Fact]
        public void SaveDocDataInput_Should_Require_Doc_Data_Pk()
        {
            var property = typeof(ShipmentSaveDocDataInput).GetProperty(nameof(ShipmentSaveDocDataInput.doc_data_pk));

            property.ShouldNotBeNull();
            property.GetCustomAttributes(typeof(RequiredAttribute), true).Length.ShouldBe(1);
        }

        [Fact]
        public void SaveDocDataSql_Should_Update_Only_Existing_Doc_Data()
        {
            var sql = ShipmentSwitchBillApplication.BuildSaveDocDataSql();

            sql.ShouldContain("BEGIN TRANSACTION");
            sql.ShouldContain("COMMIT TRANSACTION");
            sql.ShouldContain("WITH (UPDLOCK, HOLDLOCK)");
            sql.ShouldContain("Shipment doc data not found.");
            sql.ShouldContain("UPDATE job_doc_data");
            sql.ShouldContain("WHERE pk = @doc_data_pk");
            sql.ShouldContain("AND parent_table = 'SHP'");
            sql.ShouldContain("AND related_key = @shipment_pk");
            sql.ShouldContain("CAST(1 AS BIT) AS updated");
            sql.ShouldNotContain("INSERT INTO job_doc_data");
            sql.ShouldNotContain("NEWID()");
            sql.ShouldNotContain("@created");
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
