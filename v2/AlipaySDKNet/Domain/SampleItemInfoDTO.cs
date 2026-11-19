using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// SampleItemInfoDTO Data Structure.
    /// </summary>
    [Serializable]
    public class SampleItemInfoDTO : AopObject
    {
        /// <summary>
        /// 外部商户的商品编码（对应商品接口中的sku_code），外部商户的商品唯一标识
        /// </summary>
        [XmlElement("sku_code")]
        public string SkuCode { get; set; }
    }
}
