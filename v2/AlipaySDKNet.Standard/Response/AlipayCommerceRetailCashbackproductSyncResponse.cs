using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceRetailCashbackproductSyncResponse.
    /// </summary>
    public class AlipayCommerceRetailCashbackproductSyncResponse : AopResponse
    {
        /// <summary>
        /// 分众返现活动根据product_type和product_id在分众服务侧生成的shan唯一主键
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }
    }
}
