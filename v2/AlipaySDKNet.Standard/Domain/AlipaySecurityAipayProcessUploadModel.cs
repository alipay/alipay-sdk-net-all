using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySecurityAipayProcessUploadModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySecurityAipayProcessUploadModel : AopObject
    {
        /// <summary>
        /// 设备身份凭证，在预热、领取成功时获取
        /// </summary>
        [XmlElement("device_token")]
        public string DeviceToken { get; set; }

        /// <summary>
        /// 以json字符串的格式的数据上报
        /// </summary>
        [XmlElement("report_data")]
        public string ReportData { get; set; }
    }
}
