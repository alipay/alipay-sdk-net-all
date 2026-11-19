using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayEcoCityserviceMessageRecordQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayEcoCityserviceMessageRecordQueryModel : AopObject
    {
        /// <summary>
        /// 批量查询数据条数，根据用户场景拆分数据条数，一个用户对应一个msg对象
        /// </summary>
        [XmlElement("batch_size")]
        public long BatchSize { get; set; }

        /// <summary>
        /// 接口查询对应的时间范围，开始时间
        /// </summary>
        [XmlElement("begin_time")]
        public string BeginTime { get; set; }

        /// <summary>
        /// 敏感字段加密类型，目前支持md5,sm3; 值为md5时，certificate_number需传入md5值，certificate_username传入未加密值 值为sm3时，certificate_number+certificate_username均需传入sm3加密后值
        /// </summary>
        [XmlElement("encrypt_type")]
        public string EncryptType { get; set; }

        /// <summary>
        /// 接口查询对应的时间范围，截止时间
        /// </summary>
        [XmlElement("end_time")]
        public string EndTime { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("msg_list")]
        [XmlArrayItem("eco_message_record_query")]
        public List<EcoMessageRecordQuery> MsgList { get; set; }
    }
}
