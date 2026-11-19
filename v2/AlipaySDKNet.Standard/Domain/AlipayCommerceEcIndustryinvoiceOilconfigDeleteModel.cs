using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilconfigDeleteModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEcIndustryinvoiceOilconfigDeleteModel : AopObject
    {
        /// <summary>
        /// 待删除规则对应的19位完整成品油税收分类编码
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
