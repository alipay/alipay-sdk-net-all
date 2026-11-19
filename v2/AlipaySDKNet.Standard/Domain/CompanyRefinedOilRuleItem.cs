using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CompanyRefinedOilRuleItem Data Structure.
    /// </summary>
    [Serializable]
    public class CompanyRefinedOilRuleItem : AopObject
    {
        /// <summary>
        /// 批量下载量，单位为升。取值为100至100000的整数，以字符串传递。
        /// </summary>
        [XmlElement("batch_quantity_l")]
        public string BatchQuantityL { get; set; }

        /// <summary>
        /// 完整19位数字税收分类编码，须为系统支持的成品油税编；同一次保存请求中不能重复。
        /// </summary>
        [XmlElement("item_tax_code")]
        public string ItemTaxCode { get; set; }
    }
}
