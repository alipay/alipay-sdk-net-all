using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalDeviceSosSendResponse.
    /// </summary>
    public class AlipayCommerceMedicalDeviceSosSendResponse : AopResponse
    {
        /// <summary>
        /// 平台生成的援助唯一标识
        /// </summary>
        [XmlElement("assistance_id")]
        public string AssistanceId { get; set; }

        /// <summary>
        /// CONFIRMED：已确认；PENDING：待确认；REJECTED：已拒绝
        /// </summary>
        [XmlElement("operation_result")]
        public string OperationResult { get; set; }

        /// <summary>
        /// 最新已确认的救援状态；尚未收到履约状态通知时可为空
        /// </summary>
        [XmlElement("rescue_status")]
        public string RescueStatus { get; set; }
    }
}
