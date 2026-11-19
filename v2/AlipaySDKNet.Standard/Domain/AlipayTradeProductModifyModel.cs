using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayTradeProductModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayTradeProductModifyModel : AopObject
    {
        /// <summary>
        /// 该商品默认价格id
        /// </summary>
        [XmlElement("default_price_id")]
        public string DefaultPriceId { get; set; }

        /// <summary>
        /// 商品描述
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// 商品元数据
        /// </summary>
        [XmlElement("metadata")]
        public string Metadata { get; set; }

        /// <summary>
        /// 商品名称，建议命名格式：服务名-等级/版本-周期 e.g：AI视频Token包-高级会员-月度订阅
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 本次更新的商品id
        /// </summary>
        [XmlElement("product_id")]
        public string ProductId { get; set; }
    }
}
