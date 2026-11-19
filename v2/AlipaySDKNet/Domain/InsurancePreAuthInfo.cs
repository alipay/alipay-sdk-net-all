using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// InsurancePreAuthInfo Data Structure.
    /// </summary>
    [Serializable]
    public class InsurancePreAuthInfo : AopObject
    {
        /// <summary>
        /// 格式：yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("apply_time")]
        public string ApplyTime { get; set; }

        /// <summary>
        /// 是否为主预授权单
        /// </summary>
        [XmlElement("main_pre_auth")]
        public bool MainPreAuth { get; set; }

        /// <summary>
        /// 预授权单号
        /// </summary>
        [XmlElement("pre_auth_no")]
        public string PreAuthNo { get; set; }

        /// <summary>
        /// 示例：100.00 单位：元 保留俩位小数
        /// </summary>
        [XmlElement("pre_auth_quota")]
        public string PreAuthQuota { get; set; }

        /// <summary>
        /// 子预授权单号
        /// </summary>
        [XmlElement("sub_pre_auth_no")]
        public string SubPreAuthNo { get; set; }
    }
}
