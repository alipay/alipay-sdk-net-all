using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipaySocialBaseLifecreationShortplayModifyResponse.
    /// </summary>
    public class AlipaySocialBaseLifecreationShortplayModifyResponse : AopResponse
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
        /// 新版本号（每次编辑 +1）
        /// </summary>
        [XmlElement("lib_version")]
        public string LibVersion { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [XmlElement("update_time")]
        public string UpdateTime { get; set; }
    }
}
