using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceRetailCashbackproductBatchsendModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceRetailCashbackproductBatchsendModel : AopObject
    {
        /// <summary>
        /// 操作类型
        /// </summary>
        [XmlElement("operate_type")]
        public string OperateType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("products")]
        [XmlArrayItem("string")]
        public List<string> Products { get; set; }
    }
}
