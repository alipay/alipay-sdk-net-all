using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilinventoryReturnModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEcIndustryinvoiceOilinventoryReturnModel : AopObject
    {
        /// <summary>
        /// 19位完整成品油税收分类编码
        /// </summary>
        [XmlElement("item_tax_code")]
        public string ItemTaxCode { get; set; }

        /// <summary>
        /// 指定退回的成品油库存数量，单位为升，须为大于0的数字
        /// </summary>
        [XmlElement("quantity_l")]
        public string QuantityL { get; set; }

        /// <summary>
        /// 已授权企业的纳税人识别号，须与网关授权商户对应
        /// </summary>
        [XmlElement("tax_no")]
        public string TaxNo { get; set; }
    }
}
