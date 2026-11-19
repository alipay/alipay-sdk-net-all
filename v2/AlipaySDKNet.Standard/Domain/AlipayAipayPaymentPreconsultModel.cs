using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayAipayPaymentPreconsultModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayAipayPaymentPreconsultModel : AopObject
    {
        /// <summary>
        /// 业务标识
        /// </summary>
        [XmlElement("biz_identity")]
        public string BizIdentity { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("biz_order_list")]
        [XmlArrayItem("ai_pay_consult_biz_order_request")]
        public List<AiPayConsultBizOrderRequest> BizOrderList { get; set; }

        /// <summary>
        /// 业务场景
        /// </summary>
        [XmlElement("biz_scene")]
        public string BizScene { get; set; }

        /// <summary>
        /// 商户优惠金额，单位为元
        /// </summary>
        [XmlElement("merchant_discount_amount")]
        public string MerchantDiscountAmount { get; set; }

        /// <summary>
        /// 订单金额，单位为元
        /// </summary>
        [XmlElement("order_amount")]
        public string OrderAmount { get; set; }

        /// <summary>
        /// 用户身份
        /// </summary>
        [XmlElement("user_identity")]
        public UserIdentityData UserIdentity { get; set; }
    }
}
