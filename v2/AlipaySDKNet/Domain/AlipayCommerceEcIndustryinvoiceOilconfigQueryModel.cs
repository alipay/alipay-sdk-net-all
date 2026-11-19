using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilconfigQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEcIndustryinvoiceOilconfigQueryModel : AopObject
    {
        /// <summary>
        /// 19位完整成品油税收分类编码；不筛选时不传该字段，不要传空字符串。
        /// </summary>
        [XmlElement("item_tax_code")]
        public string ItemTaxCode { get; set; }

        /// <summary>
        /// 页码，从1开始；不传时默认为1。
        /// </summary>
        [XmlElement("page_num")]
        public long PageNum { get; set; }

        /// <summary>
        /// 每页条数，取值1至100的整数；不传时默认为10。
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 已授权企业的纳税人识别号，须与网关授权商户对应
        /// </summary>
        [XmlElement("tax_no")]
        public string TaxNo { get; set; }
    }
}
