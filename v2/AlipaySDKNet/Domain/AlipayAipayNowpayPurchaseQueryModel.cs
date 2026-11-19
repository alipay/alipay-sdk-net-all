using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayNowpayPurchaseQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayNowpayPurchaseQueryModel : AopObject
    {
        /// <summary>
        /// 平台买家标识
        /// </summary>
        [XmlElement("external_buyer_id")]
        public string ExternalBuyerId { get; set; }

        /// <summary>
        /// 平台商品所有者标识
        /// </summary>
        [XmlElement("external_owner_id")]
        public string ExternalOwnerId { get; set; }

        /// <summary>
        /// 外部商品标识
        /// </summary>
        [XmlElement("out_product_id")]
        public string OutProductId { get; set; }

        /// <summary>
        /// purchase.create 创建购买链接时传入的请求幂等号。额度包场景尽量传，否则超过半小时订单无法查询结果
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// purchase.create/consult 响应中的购买链接标识。
        /// </summary>
        [XmlElement("purchase_link_id")]
        public string PurchaseLinkId { get; set; }

        /// <summary>
        /// purchase.create 创建购买链接时若有指定档位需传
        /// </summary>
        [XmlElement("sku_id")]
        public string SkuId { get; set; }
    }
}
