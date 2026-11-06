using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Booking.helpers
{
    /// <summary>
    /// 维护 Shipping Instruction 允许由 eBooking 修改的 Doc Data 字段。
    /// </summary>
    public static class BookingSiEditableDocDataHelper
    {
        /// <summary>
        /// 将 SI Submit 与 Booking Save 共用的可编辑字段写入已有 Doc Data。
        /// </summary>
        /// <param name="docData">SJC Booking Release 已创建的 eBooking Doc Data。</param>
        /// <param name="input">eBooking 提交的 Doc Data。</param>
        public static void Apply(JOB_DOC_DATA docData, JobDocDataCreateUpdateDtoInput input)
        {
            if (docData == null || input == null)
            {
                return;
            }

            docData.shipper_code = input.shipper_code;
            docData.shipper_name = input.shipper_name;
            docData.shipper_name_desc = input.shipper_name_desc;
            docData.shipper_address1 = input.shipper_address1;
            docData.shipper_address2 = input.shipper_address2;
            docData.shipper_address3 = input.shipper_address3;
            docData.shipper_address_desc = input.shipper_address_desc;
            docData.shipper_city = input.shipper_city;
            docData.shipper_state = input.shipper_state;
            docData.shipper_postal = input.shipper_postal;
            docData.shipper_country = input.shipper_country;
            docData.shipper_contact = input.shipper_contact;
            docData.shipper_email = input.shipper_email;
            docData.shipper_phone = input.shipper_phone;
            docData.shipper_fax = input.shipper_fax;
            docData.shipper_contact_desc = input.shipper_contact_desc;
            docData.consignee_code = input.consignee_code;
            docData.consignee_name = input.consignee_name;
            docData.consignee_name_desc = input.consignee_name_desc;
            docData.consignee_address_desc = input.consignee_address_desc;
            docData.consignee_address1 = input.consignee_address1;
            docData.consignee_address2 = input.consignee_address2;
            docData.consignee_address3 = input.consignee_address3;
            docData.consignee_city = input.consignee_city;
            docData.consignee_state = input.consignee_state;
            docData.consignee_postal = input.consignee_postal;
            docData.consignee_country = input.consignee_country;
            docData.consignee_contact = input.consignee_contact;
            docData.consignee_email = input.consignee_email;
            docData.consignee_phone = input.consignee_phone;
            docData.consignee_fax = input.consignee_fax;
            docData.consignee_contact_desc = input.consignee_contact_desc;
            docData.np1_address_desc = input.np1_address_desc;
            docData.np1_code = input.np1_code;
            docData.np1_name = input.np1_name;
            docData.np1_address1 = input.np1_address1;
            docData.np1_address2 = input.np1_address2;
            docData.np1_address3 = input.np1_address3;
            docData.np1_city = input.np1_city;
            docData.np1_state = input.np1_state;
            docData.np1_postal = input.np1_postal;
            docData.np1_country = input.np1_country;
            docData.np1_contact = input.np1_contact;
            docData.np1_email = input.np1_email;
            docData.np1_phone = input.np1_phone;
            docData.np1_fax = input.np1_fax;
            docData.np2_address_desc = input.np2_address_desc;
            docData.np2_code = input.np2_code;
            docData.np2_name = input.np2_name;
            docData.np2_address1 = input.np2_address1;
            docData.np2_address2 = input.np2_address2;
            docData.np2_address3 = input.np2_address3;
            docData.np2_city = input.np2_city;
            docData.np2_state = input.np2_state;
            docData.np2_postal = input.np2_postal;
            docData.np2_country = input.np2_country;
            docData.np2_contact = input.np2_contact;
            docData.np2_email = input.np2_email;
            docData.np2_phone = input.np2_phone;
            docData.np2_fax = input.np2_fax;
            docData.shipper_load_and_count = input.shipper_load_and_count;
            docData.freight_terms = input.freight_terms;
            docData.delivery_mode = input.delivery_mode;
            docData.pay_at = input.pay_at;
            docData.no_of_package_desc = input.no_of_package_desc;
            docData.gross_weight_desc = input.gross_weight_desc;
            docData.cbm_desc = input.cbm_desc;
            docData.marks_nos = input.marks_nos;
            docData.goods_description = input.goods_description;
            docData.say_total = input.say_total;
            docData.wooden = input.wooden;
            docData.wooden_desc = input.wooden_desc;
            docData.number_of_original = input.number_of_original;
        }
    }
}
