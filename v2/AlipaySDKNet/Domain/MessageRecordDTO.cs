using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// MessageRecordDTO Data Structure.
    /// </summary>
    [Serializable]
    public class MessageRecordDTO : AopObject
    {
        /// <summary>
        /// success、fail 消息推送成功 /消息推送失败
        /// </summary>
        [XmlElement("send_result")]
        public string SendResult { get; set; }

        /// <summary>
        /// 用户传进来的消息唯一键
        /// </summary>
        [XmlElement("uuid")]
        public string Uuid { get; set; }
    }
}
