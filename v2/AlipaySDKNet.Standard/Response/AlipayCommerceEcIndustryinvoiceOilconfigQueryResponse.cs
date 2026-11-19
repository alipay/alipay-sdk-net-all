using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilconfigQueryResponse.
    /// </summary>
    public class AlipayCommerceEcIndustryinvoiceOilconfigQueryResponse : AopResponse
    {
        /// <summary>
        /// 当前页实际返回的规则条数，无记录时为0。
        /// </summary>
        [XmlElement("curr_page_size")]
        public long CurrPageSize { get; set; }

        /// <summary>
        /// 当前页码，从1开始。
        /// </summary>
        [XmlElement("page_num")]
        public long PageNum { get; set; }

        /// <summary>
        /// 本次查询的每页条数。
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 查询到的成品油库存配置规则列表，无数据时返回空列表
        /// </summary>
        [XmlArray("rule_list")]
        [XmlArrayItem("company_refined_oil_rule_query_open_item")]
        public List<CompanyRefinedOilRuleQueryOpenItem> RuleList { get; set; }

        /// <summary>
        /// 企业纳税人识别号
        /// </summary>
        [XmlElement("tax_no")]
        public string TaxNo { get; set; }

        /// <summary>
        /// 符合查询条件的规则总数。
        /// </summary>
        [XmlElement("total_size")]
        public long TotalSize { get; set; }
    }
}
