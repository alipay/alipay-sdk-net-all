using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilconfigSaveResponse.
    /// </summary>
    public class AlipayCommerceEcIndustryinvoiceOilconfigSaveResponse : AopResponse
    {
        /// <summary>
        /// 本次新增或修改后保存的成品油库存规则列表，按请求顺序返回，仅包含税收分类编码和批量下载量。
        /// </summary>
        [XmlArray("rule_list")]
        [XmlArrayItem("company_refined_oil_rule_item")]
        public List<CompanyRefinedOilRuleItem> RuleList { get; set; }
    }
}
