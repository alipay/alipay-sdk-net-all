using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CustomerCheckInfoDTO Data Structure.
    /// </summary>
    [Serializable]
    public class CustomerCheckInfoDTO : AopObject
    {
        /// <summary>
        /// BD部分
        /// </summary>
        [XmlElement("bd_dept_name")]
        public string BdDeptName { get; set; }

        /// <summary>
        /// BD花名
        /// </summary>
        [XmlElement("bd_name")]
        public string BdName { get; set; }

        /// <summary>
        /// BD工号
        /// </summary>
        [XmlElement("bd_work_no")]
        public string BdWorkNo { get; set; }

        /// <summary>
        /// 合作实体编码
        /// </summary>
        [XmlElement("bid")]
        public string Bid { get; set; }

        /// <summary>
        /// 客户编码
        /// </summary>
        [XmlElement("cid")]
        public string Cid { get; set; }

        /// <summary>
        /// 客户常用名
        /// </summary>
        [XmlElement("customer_short_name")]
        public string CustomerShortName { get; set; }

        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        [XmlElement("ep_cert_no")]
        public string EpCertNo { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [XmlElement("ep_name")]
        public string EpName { get; set; }

        /// <summary>
        /// 匹配类型
        /// </summary>
        [XmlElement("match_type")]
        public string MatchType { get; set; }
    }
}
