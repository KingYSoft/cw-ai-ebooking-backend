using Abp.Authorization;
using Abp.Localization;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService.Authorization
{
    public class MyAuthorizationProvider : AuthorizationProvider
    {
        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            var root = context.CreatePermission(PermissionNameConsts.PERMISSION_ROOT, L("Permission.Root"));
            root.CreateChildPermission(PermissionNameConsts.PERMISSION_DASHBOARD, L("Permission.Dashboard"));

            var freight = root.CreateChildPermission(PermissionNameConsts.PERMISSION_FREIGHT, L("Permission.Freight"));
            freight.CreateChildPermission(PermissionNameConsts.PERMISSION_FREIGHT_BOOKING, L("Permission.Freight.Booking"));
            // business.CreateChildPermission(PermissionNameConsts.PERMISSION_BUSINESS_BOOKING, L("Permission.Business.Booking"));
            // business.CreateChildPermission(PermissionNameConsts.PERMISSION_BUSINESS_SHIPMENT, L("Permission.Business.Shipment"));
            // business.CreateChildPermission(PermissionNameConsts.PERMISSION_BUSINESS_CONSOLIDATION, L("Permission.Business.Consolidation"));
            // business.CreateChildPermission(PermissionNameConsts.PERMISSION_BUSINESS_CARRIER_CONTRACT, L("Permission.Business.CarrierContract"));
            // business.CreateChildPermission(PermissionNameConsts.PERMISSION_BUSINESS_CONSIGNEE_CONTRACT, L("Permission.Business.ConsigneeContract"));
            // business.CreateChildPermission(PermissionNameConsts.PERMISSION_BUSINESS_REPORTS, L("Permission.Business.Reports"));
            // var document = root.CreateChildPermission(PermissionNameConsts.PERMISSION_DOCUMENT, L("Permission.Document"));
            // document.CreateChildPermission(PermissionNameConsts.PERMISSION_DOCUMENT_UPLOAD, L("Permission.Document.Upload"));
            // document.CreateChildPermission(PermissionNameConsts.PERMISSION_DOCUMENT_DOCS_OCR, L("Permission.Document.DocsOCR"));
            // document.CreateChildPermission(PermissionNameConsts.PERMISSION_DOCUMENT_DOCS_CHECKLIST, L("Permission.Document.DocsChecklist"));
            // var control = root.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL, L("Permission.Control"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_PAYMENT_APPROVAL, L("Permission.Control.PaymentApproval"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_VAT_INVOICE_APPROVAL, L("Permission.Control.VATInvoiceApproval"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_BL_RELEASE_APPROVAL, L("Permission.Control.BLReleaseApproval"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_CREDIT_LIMIT_APPROVAL, L("Permission.Control.CreditLimitApproval"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_EXCHANGE_RATE_APPROVAL, L("Permission.Control.ExchangeRateApproval"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_VOID_INVOICE_APPROVAL, L("Permission.Control.VoidInvoiceApproval"));
            // control.CreateChildPermission(PermissionNameConsts.PERMISSION_CONTROL_JOB_RE_OPEN_APPROVAL, L("Permission.Control.JobReOpenApproval"));

            var warehouse = root.CreateChildPermission(PermissionNameConsts.PERMISSION_WAREHOUSE, L("Permission.Warehouse"));
            warehouse.CreateChildPermission(PermissionNameConsts.PERMISSION_WAREHOUSE_BOOKING, L("Permission.Warehouse.Booking"));

            // var po = root.CreateChildPermission(PermissionNameConsts.PERMISSION_PO_MANAGEMENT, L("Permission.PoManagement"));
            // po.CreateChildPermission(PermissionNameConsts.PERMISSION_PO_DETAILS, L("Permission.PoManagement.PoDetails"));
            // po.CreateChildPermission(PermissionNameConsts.PERMISSION_PO_REPORTS, L("Permission.PoManagement.PoReports"));

            // var settlement = root.CreateChildPermission(PermissionNameConsts.PERMISSION_SETTLEMENT, L("Permission.Settlement"));
            // settlement.CreateChildPermission(PermissionNameConsts.PERMISSION_SETTLEMENT_RECEIVABLE_TRANSACTIONS, L("Permission.Settlement.ReceivableTransactions"));
            // settlement.CreateChildPermission(PermissionNameConsts.PERMISSION_SETTLEMENT_PAYABLE_TRANSACTIONS, L("Permission.Settlement.PayableTransactions"));
            // settlement.CreateChildPermission(PermissionNameConsts.PERMISSION_SETTLEMENT_MATCH_TRANSACTIONS, L("Permission.Settlement.MatchTransactions"));
            // settlement.CreateChildPermission(PermissionNameConsts.PERMISSION_SETTLEMENT_STATEMENTS, L("Permission.Settlement.Statements"));
            // settlement.CreateChildPermission(PermissionNameConsts.PERMISSION_SETTLEMENT_REPORTS, L("Permission.Settlement.Reports"));

            // var edi = root.CreateChildPermission(PermissionNameConsts.PERMISSION_EDI, L("Permission.EDI"));
            // edi.CreateChildPermission(PermissionNameConsts.PERMISSION_EDI_CUSTOMIZATION, L("Permission.EDI.Customization"));
            // edi.CreateChildPermission(PermissionNameConsts.PERMISSION_EDI_MESSAGE_LOG, L("Permission.EDI.MessageLog"));
            // edi.CreateChildPermission(PermissionNameConsts.PERMISSION_EDI_CUSTOMS_FILING, L("Permission.EDI.CustomsFiling"));
            // edi.CreateChildPermission(PermissionNameConsts.PERMISSION_EDI_API_WITH_ACCOUNTING_SOFTWARE, L("Permission.EDI.APIWithAccountingSoftware"));
            // edi.CreateChildPermission(PermissionNameConsts.PERMISSION_EDI_EVGM, L("Permission.EDI.EVgm"));

            // var bi = root.CreateChildPermission(PermissionNameConsts.PERMISSION_BI, L("Permission.BI"));
            // bi.CreateChildPermission(PermissionNameConsts.PERMISSION_BI_COST_ANALYSIS, L("Permission.BI.CostAnalysis"));

            // var maintain = root.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN, L("Permission.Maintain"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_AIRLINES, L("Permission.Maintain.Airlines"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_BANK, L("Permission.Maintain.Bank"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_CHARTER_FLIGHT, L("Permission.Maintain.CharterFlight"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_CHARGE_CODE, L("Permission.Maintain.ChargeCode"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_COMMODITIES, L("Permission.Maintain.Commodities"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_CONTAINERS, L("Permission.Maintain.Containers"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_CURRENCY, L("Permission.Maintain.Currency"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_EQUIPMENT, L("Permission.Maintain.Equipment"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_EXCHANGE_RATE, L("Permission.Maintain.ExchangeRate"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_MAWB_STOCK, L("Permission.Maintain.MAWBStock"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_ORGANIZATION, L("Permission.Maintain.Organization"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_PACKAGE_TYPES, L("Permission.Maintain.PackageTypes"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_PORT_CODE, L("Permission.Maintain.PortCode"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_SERVICE_LEVEL, L("Permission.Maintain.ServiceLevel"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_SHIPPING_LINES, L("Permission.Maintain.ShippingLines"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_SHIPPING_SCHEDULE, L("Permission.Maintain.ShippingSchedule"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_INTERNATIONAL_ZONE, L("Permission.Maintain.InternationalZone"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_WAREHOUSE, L("Permission.Maintain.Warehouse"));
            // maintain.CreateChildPermission(PermissionNameConsts.PERMISSION_MAINTAIN_VESSEL, L("Permission.Maintain.Vessel"));


            // system
            var system = root.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM, L("Permission.System"));
            system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_USER, L("Permission.System.User"));
            system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_GROUP, L("Permission.System.Group"));
            var partyGroup = system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_GROUP, L("Permission.System.PartyGroup"));
            // partyGroup.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_GROUP_VIEW, L("Permission.System.PartyGroup.View"));
            // partyGroup.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_GROUP_EDIT, L("Permission.System.PartyGroup.Edit"));
            // system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_ROLE, L("Permission.System.PartyRole"));
            // system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_COMPANY, L("Permission.System.Company"));
            // system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_BRANCH, L("Permission.System.Branch"));
            // system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_DEPARTMENT, L("Permission.System.Department"));
            system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_SECURITY, L("Permission.System.Security"));
            system.CreateChildPermission(PermissionNameConsts.PERMISSION_SYSTEM_LOGS, L("Permission.System.Logs"));
        }


        private static LocalizableString L(string name)
        {
            return new LocalizableString(name, SjcEBookingConsts.LocalizationSourceName);
        }
    }
}