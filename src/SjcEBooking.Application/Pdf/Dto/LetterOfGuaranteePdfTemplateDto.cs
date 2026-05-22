using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Arrival Letter of Guarantee PDF 模板渲染模型。
    /// </summary>
    public class LetterOfGuaranteePdfTemplateDto
    {
        public string CompanyLogoBase64 { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddress1 { get; set; }
        public string CompanyAddress2 { get; set; }
        public string CompanyAddressMultiLine { get; set; }
        public string CompanyPhone { get; set; }

        public string Title { get; set; }

        public string PageText { get; set; }

        public string RecipientBlock { get; set; }

        public string ShipmentNo { get; set; }

        public string ConsolNo { get; set; }

        public string PrintedDate { get; set; }

        public string AvailableDate { get; set; }

        public string PrintedBy { get; set; }

        public string ConsignorBlock { get; set; }

        public string ConsigneeBlock { get; set; }

        public string VesselVoyageImoText { get; set; }

        public string WeightText { get; set; }

        public string VolumeText { get; set; }

        public string ChargeableText { get; set; }

        public string PortOfLoadingText { get; set; }

        public string EtdText { get; set; }

        public string PortOfDischargeText { get; set; }

        public string EtaText { get; set; }

        public string GoodsDescription { get; set; }

        public string OceanBillOfLading { get; set; }

        public string HouseBillOfLading { get; set; }

        public string MarksAndNumbers { get; set; }

        //public LetterOfGuaranteeContainerRow ContainerRow { get; set; } = new LetterOfGuaranteeContainerRow();
        public List<LetterOfGuaranteeContainerRow> ContainerRow { get; set; } = new List<LetterOfGuaranteeContainerRow>();

        public string DeclarationTitle { get; set; }

        public string DeclarationIntro1 { get; set; }

        public string DeclarationIntro2 { get; set; }

        public List<string> DeclarationClauses { get; set; } = new List<string>();

        public string SignatureLabel { get; set; }

        public string SignatureDateLabel { get; set; }

        public string CompanyStampLabel { get; set; }

        public string AuthorisedSignatoryLabel { get; set; }
    }

    /// <summary>
    /// Arrival Letter of Guarantee 的集装箱单行渲染模型。
    /// </summary>
    public class LetterOfGuaranteeContainerRow
    {
        public string ContainerNo { get; set; }

        public string SealNo { get; set; }

        public string TypeText { get; set; }

        public string WeightText { get; set; }

        public string VolumeText { get; set; }

        public string PacksText { get; set; }
    }
}
