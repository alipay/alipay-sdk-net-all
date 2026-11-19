using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMsaasMediarecogAivisionstoredShopUpgradeModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMsaasMediarecogAivisionstoredShopUpgradeModel : AopObject
    {
        /// <summary>
        /// 2088开头的账号id
        /// </summary>
        [XmlElement("isv_pid")]
        public string IsvPid { get; set; }

        /// <summary>
        /// 门店名
        /// </summary>
        [XmlElement("shop_name")]
        public string ShopName { get; set; }

        /// <summary>
        /// 门店唯一id
        /// </summary>
        [XmlElement("shop_pid")]
        public string ShopPid { get; set; }
    }
}
