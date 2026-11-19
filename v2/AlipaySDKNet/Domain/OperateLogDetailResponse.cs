using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// OperateLogDetailResponse Data Structure.
    /// </summary>
    [Serializable]
    public class OperateLogDetailResponse : AopObject
    {
        /// <summary>
        /// 操作时间，格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("date")]
        public string Date { get; set; }

        /// <summary>
        /// 操作记录ID
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("operate_details")]
        [XmlArrayItem("string")]
        public List<string> OperateDetails { get; set; }

        /// <summary>
        /// 操作IP，已脱敏，可能为空
        /// </summary>
        [XmlElement("operate_ip")]
        public string OperateIp { get; set; }

        /// <summary>
        /// 操作来源枚举名，如 PORTAL、MAPI
        /// </summary>
        [XmlElement("operate_source")]
        public string OperateSource { get; set; }

        /// <summary>
        /// 操作来源中文描述
        /// </summary>
        [XmlElement("operate_source_zh")]
        public string OperateSourceZh { get; set; }

        /// <summary>
        /// 操作人信息，已脱敏
        /// </summary>
        [XmlElement("operation_staff_name")]
        public string OperationStaffName { get; set; }

        /// <summary>
        /// 操作角色枚举名，如 MASTER等
        /// </summary>
        [XmlElement("operation_staff_type")]
        public string OperationStaffType { get; set; }

        /// <summary>
        /// 操作角色中文描述
        /// </summary>
        [XmlElement("operation_staff_type_zh")]
        public string OperationStaffTypeZh { get; set; }

        /// <summary>
        /// 操作目标维度枚举名，如 PLAN、CREATIVE
        /// </summary>
        [XmlElement("operation_target")]
        public string OperationTarget { get; set; }

        /// <summary>
        /// 操作目标维度中文名称
        /// </summary>
        [XmlElement("operation_target_zh")]
        public string OperationTargetZh { get; set; }

        /// <summary>
        /// 操作动作枚举名，如 NEW、MODIFY、DELETE
        /// </summary>
        [XmlElement("operation_type")]
        public string OperationType { get; set; }

        /// <summary>
        /// 操作动作中文描述
        /// </summary>
        [XmlElement("operation_type_zh")]
        public string OperationTypeZh { get; set; }

        /// <summary>
        /// 操作对象ID，可能为空字符串
        /// </summary>
        [XmlElement("target_id")]
        public string TargetId { get; set; }

        /// <summary>
        /// 操作对象名称，可能为空
        /// </summary>
        [XmlElement("target_name")]
        public string TargetName { get; set; }
    }
}
