using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayMsaasMediarecogAivisionstoredShopApplyResponse.
    /// </summary>
    public class AlipayMsaasMediarecogAivisionstoredShopApplyResponse : AopResponse
    {
        /// <summary>
        /// 机具类型
        /// </summary>
        [XmlElement("category_name")]
        public string CategoryName { get; set; }

        /// <summary>
        /// 系统类型
        /// </summary>
        [XmlElement("os_type")]
        public string OsType { get; set; }

        /// <summary>
        /// 系统版本号
        /// </summary>
        [XmlElement("os_version")]
        public string OsVersion { get; set; }

        /// <summary>
        /// smile版本号
        /// </summary>
        [XmlElement("smile_version")]
        public string SmileVersion { get; set; }

        /// <summary>
        /// 机具SN
        /// </summary>
        [XmlElement("sn")]
        public string Sn { get; set; }
    }
}
