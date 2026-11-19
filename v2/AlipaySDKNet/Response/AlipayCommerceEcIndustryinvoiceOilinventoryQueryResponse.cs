using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceEcIndustryinvoiceOilinventoryQueryResponse.
    /// </summary>
    public class AlipayCommerceEcIndustryinvoiceOilinventoryQueryResponse : AopResponse
    {
        /// <summary>
        /// 企业成品油库存列表，无数据时返回空数组
        /// </summary>
        [XmlArray("inventory_list")]
        [XmlArrayItem("company_refined_oil_inventory_item")]
        public List<CompanyRefinedOilInventoryItem> InventoryList { get; set; }
    }
}
