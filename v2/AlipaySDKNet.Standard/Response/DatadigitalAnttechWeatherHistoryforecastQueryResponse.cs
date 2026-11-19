using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// DatadigitalAnttechWeatherHistoryforecastQueryResponse.
    /// </summary>
    public class DatadigitalAnttechWeatherHistoryforecastQueryResponse : AopResponse
    {
        /// <summary>
        /// false表示结果准备中，此时仅返回request_id和data_ready；true表示文件已生成，可使用download_url下载。
        /// </summary>
        [XmlElement("data_ready")]
        public bool DataReady { get; set; }

        /// <summary>
        /// 仅数据就绪时返回，下载内容为包含各子CSV的ZIP文件。链接有效期以url_expires_at为准。
        /// </summary>
        [XmlElement("download_url")]
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 提交历史预测查询时使用的原请求ID。
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// 仅数据就绪时返回，为当前下载链接的实际截止时间。新结果从发布完成起固定1小时有效，重复查询或重新签名不延长结果有效期，链接可能因凭证期限而提前失效。
        /// </summary>
        [XmlElement("url_expires_at")]
        public string UrlExpiresAt { get; set; }
    }
}
