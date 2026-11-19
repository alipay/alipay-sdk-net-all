using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CsoMinigameMinigamebaseWechatSessionSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class CsoMinigameMinigamebaseWechatSessionSyncModel : AopObject
    {
        /// <summary>
        /// {"corpId":"企业微信的企业id","groupSend":"是否群发","messageType":"消息类型：0-普通消息，1-命令消息，2-通知消息","msgId":"企微存档消息id","msgTimestamp":"消息时间戳(毫秒)","receiverId":"接收方id，单聊取toList[0]，群聊为空（会话存档场景下为客服坐席id）","receiverType":"接收方类型：visitor-访客/客户，server-客服/坐席","senderId":"发送方id（客户为企微外部联系人密文id）","senderType":"发送方类型：visitor-访客/客户，server-客服/坐席","seq":"存档位序号，严格递增，供下游幂等去重","sessionId":"IM会话id，发布时由message.getSid回填","templateCode":"消息模板码/消息类型，示例中：1-文本，2-图片","text":"文本正文，仅文本类消息有值","type":"消息子类型：text-文本，image-图片等","roomId":"群聊会话id，单聊为空","mediaMd5sum":"媒体文件md5引用，不含二进制，仅媒体类消息有值","sdkFileId":"媒体存档文件id，不含二进制，仅媒体类消息有值","resourceType":"媒体资源类型：IMAGE-图片，FILE-文件，VIDEO-视频，VOICE-语音","url":"媒体文件的下载链接，仅媒体类消息有值"}
        /// </summary>
        [XmlElement("data")]
        public string Data { get; set; }

        /// <summary>
        /// 环境id
        /// </summary>
        [XmlElement("env_id")]
        public string EnvId { get; set; }

        /// <summary>
        /// 事件时间戳
        /// </summary>
        [XmlElement("event_timestamp")]
        public long EventTimestamp { get; set; }

        /// <summary>
        /// id
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 应用id
        /// </summary>
        [XmlElement("im_app_id")]
        public string ImAppId { get; set; }

        /// <summary>
        /// source
        /// </summary>
        [XmlElement("source")]
        public string Source { get; set; }

        /// <summary>
        /// 租户id
        /// </summary>
        [XmlElement("tnt_inst_id")]
        public string TntInstId { get; set; }

        /// <summary>
        /// type
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
