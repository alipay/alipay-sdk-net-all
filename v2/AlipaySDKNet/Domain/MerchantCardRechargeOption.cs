using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// MerchantCardRechargeOption Data Structure.
    /// </summary>
    [Serializable]
    public class MerchantCardRechargeOption : AopObject
    {
        /// <summary>
        /// 续充原价，单位分。根据续充售价+主售价和主原价等比例计算出该续充原价。
        /// </summary>
        [XmlElement("recharge_origin_price")]
        public long RechargeOriginPrice { get; set; }

        /// <summary>
        /// 续充售价，单位分。
        /// </summary>
        [XmlElement("recharge_sale_price")]
        public long RechargeSalePrice { get; set; }
    }
}
