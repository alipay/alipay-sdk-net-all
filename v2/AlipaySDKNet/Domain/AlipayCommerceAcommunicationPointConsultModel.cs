using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceAcommunicationPointConsultModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceAcommunicationPointConsultModel : AopObject
    {
        /// <summary>
        /// 订单金额
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [XmlElement("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 玩法场景键（promoRule 内层 key，由高阳按通兑侧玩法配置约定传入
        /// </summary>
        [XmlElement("promo_scene")]
        public string PromoScene { get; set; }

        /// <summary>
        /// 玩法场景值（promoRule 内层 value，如 top_up_home），与 promo_scene_key
        /// </summary>
        [XmlElement("promo_scene_key")]
        public string PromoSceneKey { get; set; }

        /// <summary>
        /// 场景码
        /// </summary>
        [XmlElement("scene_code")]
        public string SceneCode { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [XmlElement("user_id")]
        public string UserId { get; set; }
    }
}
