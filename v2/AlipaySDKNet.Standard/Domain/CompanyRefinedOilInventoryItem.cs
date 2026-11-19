using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CompanyRefinedOilInventoryItem Data Structure.
    /// </summary>
    [Serializable]
    public class CompanyRefinedOilInventoryItem : AopObject
    {
        /// <summary>
        /// 已下载未使用余额，单位为升，支持小数。
        /// </summary>
        [XmlElement("downloaded_not_used_quantity_l")]
        public string DownloadedNotUsedQuantityL { get; set; }

        /// <summary>
        /// 已下载量，单位为升，支持小数。
        /// </summary>
        [XmlElement("downloaded_quantity_l")]
        public string DownloadedQuantityL { get; set; }

        /// <summary>
        /// 已提交且确认尚未扣减的在途用量，单位为升，支持小数。
        /// </summary>
        [XmlElement("in_transit_quantity_l")]
        public string InTransitQuantityL { get; set; }

        /// <summary>
        /// 成品油税收分类名称，如汽油、柴油，不是92号、95号等商品名称。
        /// </summary>
        [XmlElement("item_category_name")]
        public string ItemCategoryName { get; set; }

        /// <summary>
        /// 19位完整成品油税收分类编码。
        /// </summary>
        [XmlElement("item_tax_code")]
        public string ItemTaxCode { get; set; }

        /// <summary>
        /// LOCK表示锁定，UNLOCK表示未锁定。
        /// </summary>
        [XmlElement("lock_flag")]
        public string LockFlag { get; set; }

        /// <summary>
        /// 余额扣除在途后的可退量，单位为升，支持小数。
        /// </summary>
        [XmlElement("returnable_quantity_l")]
        public string ReturnableQuantityL { get; set; }

        /// <summary>
        /// 税局记录的该油品库存总数量，单位为升，支持小数。字段后缀_l表示升（litre）。
        /// </summary>
        [XmlElement("total_quantity_l")]
        public string TotalQuantityL { get; set; }

        /// <summary>
        /// 税局侧尚可下载的该油品库存数量，单位为升，支持小数。这里的可用指可从税局下载，并非已下载未使用余额；字段后缀_l表示升（litre）。
        /// </summary>
        [XmlElement("usable_quantity_l")]
        public string UsableQuantityL { get; set; }
    }
}
