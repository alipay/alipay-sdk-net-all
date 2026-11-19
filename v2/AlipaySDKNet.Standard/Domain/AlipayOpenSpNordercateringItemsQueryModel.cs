using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayOpenSpNordercateringItemsQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayOpenSpNordercateringItemsQueryModel : AopObject
    {
        /// <summary>
        /// 设备app token
        /// </summary>
        [XmlElement("app_token")]
        public string AppToken { get; set; }

        /// <summary>
        /// 点餐端类型
        /// </summary>
        [XmlElement("client_type")]
        public string ClientType { get; set; }

        /// <summary>
        /// 桌号
        /// </summary>
        [XmlElement("desk_no")]
        public string DeskNo { get; set; }

        /// <summary>
        /// 已曝光商品 itemId 累计列表
        /// </summary>
        [XmlElement("exposed_item_list")]
        public string ExposedItemList { get; set; }

        /// <summary>
        /// 点餐回跳地址
        /// </summary>
        [XmlElement("jump_url")]
        public string JumpUrl { get; set; }

        /// <summary>
        /// 当client_type为WECHAT必填
        /// </summary>
        [XmlElement("phone")]
        public string Phone { get; set; }

        /// <summary>
        /// 对外会话标识
        /// </summary>
        [XmlElement("session_id")]
        public string SessionId { get; set; }

        /// <summary>
        /// 神券门店 ID
        /// </summary>
        [XmlElement("shop_id")]
        public string ShopId { get; set; }

        /// <summary>
        /// 支付宝用户 UID，当client_type为ALIPAY必填
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }

        /// <summary>
        /// 支付宝用户 UID当client_type为ALIPAY必填
        /// </summary>
        [XmlElement("user_open_id")]
        public string UserOpenId { get; set; }

        /// <summary>
        /// 微信用户辅助标识
        /// </summary>
        [XmlElement("wx_id")]
        public string WxId { get; set; }
    }
}
