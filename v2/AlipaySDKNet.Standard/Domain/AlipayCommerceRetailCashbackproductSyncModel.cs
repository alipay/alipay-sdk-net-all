using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackproductSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackproductSyncModel : AopObject
    {
        /// <summary>
        /// 操作类型，支持CREATE、UPDATE
        /// </summary>
        [XmlElement("operate_type")]
        public string OperateType { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        [XmlElement("product")]
        public string Product { get; set; }
    }
}
