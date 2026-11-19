using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenSpNordercateringItemsQueryResponse.
    /// </summary>
    public class AlipayOpenSpNordercateringItemsQueryResponse : AopResponse
    {
        /// <summary>
        /// 品牌跳转链接
        /// </summary>
        [XmlElement("brand_action_url")]
        public string BrandActionUrl { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("catering_goods")]
        [XmlArrayItem("catering_good_info")]
        public List<CateringGoodInfo> CateringGoods { get; set; }

        /// <summary>
        /// 会话截止时间
        /// </summary>
        [XmlElement("expires_at")]
        public string ExpiresAt { get; set; }

        /// <summary>
        /// 已曝光商品累计列表
        /// </summary>
        [XmlElement("exposed_item_list")]
        public string ExposedItemList { get; set; }

        /// <summary>
        /// 是否还有更多套餐
        /// </summary>
        [XmlElement("has_more")]
        public bool HasMore { get; set; }

        /// <summary>
        /// 用户绑定状态
        /// </summary>
        [XmlElement("identity_status")]
        public string IdentityStatus { get; set; }

        /// <summary>
        /// 对外会话标识
        /// </summary>
        [XmlElement("session_id")]
        public string SessionId { get; set; }

        /// <summary>
        /// 店铺整体跳转链接
        /// </summary>
        [XmlElement("shop_detail_url")]
        public string ShopDetailUrl { get; set; }
    }
}
