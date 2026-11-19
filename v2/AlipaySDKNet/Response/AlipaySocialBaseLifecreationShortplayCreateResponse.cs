using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipaySocialBaseLifecreationShortplayCreateResponse.
    /// </summary>
    public class AlipaySocialBaseLifecreationShortplayCreateResponse : AopResponse
    {
        /// <summary>
        /// 短剧唯一标识（剧库ID）
        /// </summary>
        [XmlElement("album_id")]
        public string AlbumId { get; set; }

        /// <summary>
        /// 成本分布图片识别结果（仅识别执行成功时填充；未传 cost_distribution 时为 null）
        /// </summary>
        [XmlElement("cost_distribution_ocr_result")]
        public CostDistributionOcrResultNode CostDistributionOcrResult { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        [XmlElement("lib_version")]
        public long LibVersion { get; set; }
    }
}
