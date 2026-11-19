using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// NowpayProduct Data Structure.
    /// </summary>
    [Serializable]
    public class NowpayProduct : AopObject
    {
        /// <summary>
        /// 创建时间，yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("gmt_create")]
        public string GmtCreate { get; set; }

        /// <summary>
        /// 修改时间，yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("gmt_modified")]
        public string GmtModified { get; set; }

        /// <summary>
        /// 外部商品 ID
        /// </summary>
        [XmlElement("out_product_id")]
        public string OutProductId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("pricing_mode_list")]
        [XmlArrayItem("pricing_mode_for_list")]
        public List<PricingModeForList> PricingModeList { get; set; }

        /// <summary>
        /// 商品描述
        /// </summary>
        [XmlElement("product_description")]
        public string ProductDescription { get; set; }

        /// <summary>
        /// 商品图标地址
        /// </summary>
        [XmlElement("product_icon_url")]
        public string ProductIconUrl { get; set; }

        /// <summary>
        /// 内部商品 ID；申请未完成时可空
        /// </summary>
        [XmlElement("product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [XmlElement("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 商品详情地址
        /// </summary>
        [XmlElement("product_url")]
        public string ProductUrl { get; set; }

        /// <summary>
        /// 申请单状态，INIT初始化/SUCCESS已上架
        /// </summary>
        [XmlElement("record_status")]
        public string RecordStatus { get; set; }
    }
}
