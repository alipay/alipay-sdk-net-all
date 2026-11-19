using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilinventoryQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEcIndustryinvoiceOilinventoryQueryModel : AopObject
    {
        /// <summary>
        /// 成品油税收分类编码，支持最长19位税编前缀查询；不传时查询全部油品库存。
        /// </summary>
        [XmlElement("item_tax_code")]
        public string ItemTaxCode { get; set; }

        /// <summary>
        /// 已授权企业的纳税人识别号，须与网关授权商户对应
        /// </summary>
        [XmlElement("tax_no")]
        public string TaxNo { get; set; }
    }
}
