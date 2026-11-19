using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMsaasMediarecogAivisionrecgSimilarproductsSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMsaasMediarecogAivisionrecgSimilarproductsSyncModel : AopObject
    {
        /// <summary>
        /// 服务商ID
        /// </summary>
        [XmlElement("isv_id")]
        public string IsvId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [XmlElement("merchant_id")]
        public string MerchantId { get; set; }

        /// <summary>
        /// 可下载的 JSON 文件 URL，服务端通过 HTTP GET 下载并解析
        /// </summary>
        [XmlElement("similar_goods_group_file_url")]
        public string SimilarGoodsGroupFileUrl { get; set; }
    }
}
