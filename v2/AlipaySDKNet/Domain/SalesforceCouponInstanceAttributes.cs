using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SalesforceCouponInstanceAttributes Data Structure.
    /// </summary>
    [Serializable]
    public class SalesforceCouponInstanceAttributes : AopObject
    {
        /// <summary>
        /// 云厂商，来自BOSS候选属性
        /// </summary>
        [XmlElement("cloud_provider")]
        public string CloudProvider { get; set; }

        /// <summary>
        /// 商品编码，来自BOSS候选属性
        /// </summary>
        [XmlElement("commodity_code")]
        public string CommodityCode { get; set; }

        /// <summary>
        /// 实例层级，来自BOSS候选属性
        /// </summary>
        [XmlElement("instance_level")]
        public string InstanceLevel { get; set; }

        /// <summary>
        /// 外部实例ID，来自BOSS候选属性
        /// </summary>
        [XmlElement("out_instance_id")]
        public string OutInstanceId { get; set; }

        /// <summary>
        /// 官网UID，来自BOSS候选属性
        /// </summary>
        [XmlElement("passport_id")]
        public string PassportId { get; set; }

        /// <summary>
        /// 付费类型，来自BOSS候选属性
        /// </summary>
        [XmlElement("pay_type")]
        public string PayType { get; set; }

        /// <summary>
        /// 关联实例ID，来自BOSS候选属性
        /// </summary>
        [XmlElement("related_instance_id")]
        public string RelatedInstanceId { get; set; }

        /// <summary>
        /// 售卖渠道，来自BOSS候选属性
        /// </summary>
        [XmlElement("sale_channel")]
        public string SaleChannel { get; set; }

        /// <summary>
        /// 实例状态，来自BOSS候选属性
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
