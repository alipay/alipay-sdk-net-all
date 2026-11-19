using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilconfigSaveModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceEcIndustryinvoiceOilconfigSaveModel : AopObject
    {
        /// <summary>
        /// 本次保存的成品油库存规则列表，单次1至200条。按税编新增或修改，不接收配置ID；同一次请求中的税编不能重复。
        /// </summary>
        [XmlArray("rule_list")]
        [XmlArrayItem("company_refined_oil_rule_item")]
        public List<CompanyRefinedOilRuleItem> RuleList { get; set; }

        /// <summary>
        /// 已授权企业的纳税人识别号，须与网关授权商户对应
        /// </summary>
        [XmlElement("tax_no")]
        public string TaxNo { get; set; }
    }
}
