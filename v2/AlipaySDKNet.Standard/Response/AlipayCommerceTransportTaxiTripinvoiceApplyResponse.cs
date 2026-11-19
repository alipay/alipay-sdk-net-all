using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceTransportTaxiTripinvoiceApplyResponse.
    /// </summary>
    public class AlipayCommerceTransportTaxiTripinvoiceApplyResponse : AopResponse
    {
        /// <summary>
        /// 开票成功后回查开票申请返回的发票图片下载地址(展示用,不保证永久有效;回查未生成或失败时为空)
        /// </summary>
        [XmlElement("img_file_url")]
        public string ImgFileUrl { get; set; }

        /// <summary>
        /// 必选 行业开票返回的发票标识
        /// </summary>
        [XmlElement("invoice_id")]
        public string InvoiceId { get; set; }

        /// <summary>
        /// 开票成功后回查开票申请返回的发票 PDF 下载地址(展示用,不保证永久有效;回查未生成或失败时为空)
        /// </summary>
        [XmlElement("pdf_file_url")]
        public string PdfFileUrl { get; set; }
    }
}
