using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CompanyRefinedOilRuleQueryOpenItem Data Structure.
    /// </summary>
    [Serializable]
    public class CompanyRefinedOilRuleQueryOpenItem : AopObject
    {
        /// <summary>
        /// 每次批量下载的成品油库存数量，单位为升，取值100至100000的整数。
        /// </summary>
        [XmlElement("batch_quantity_l")]
        public string BatchQuantityL { get; set; }

        /// <summary>
        /// 税收分类名称，如汽油、柴油，不是92号、95号等商品名称。
        /// </summary>
        [XmlElement("item_category_name")]
        public string ItemCategoryName { get; set; }

        /// <summary>
        /// 19位完整成品油税收分类编码。
        /// </summary>
        [XmlElement("item_tax_code")]
        public string ItemTaxCode { get; set; }
    }
}
