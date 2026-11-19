using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayMsaasMediarecogAiguideItemsyncSyncResponse.
    /// </summary>
    public class AlipayMsaasMediarecogAiguideItemsyncSyncResponse : AopResponse
    {
        /// <summary>
        /// Maya算法生成的AFTS推荐结果文件下载URL，由客户自行下载并解析
        /// </summary>
        [XmlElement("afts_url")]
        public string AftsUrl { get; set; }

        /// <summary>
        /// 设备ID（始终返回，便于客户关联）
        /// </summary>
        [XmlElement("n_device_id")]
        public string NDeviceId { get; set; }

        /// <summary>
        /// 设备序列号（入参传了则回显，未传则为空）
        /// </summary>
        [XmlElement("sn")]
        public string Sn { get; set; }
    }
}
