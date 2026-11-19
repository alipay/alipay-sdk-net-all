using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCareerJobinterviewInitializeResponse.
    /// </summary>
    public class AlipayCommerceCareerJobinterviewInitializeResponse : AopResponse
    {
        /// <summary>
        /// 候选人面试的专属链接，长链接。
        /// </summary>
        [XmlElement("interview_url")]
        public string InterviewUrl { get; set; }

        /// <summary>
        /// 平台生成的面试订单号；同一业务流水重复邀约返回同一个订单号。
        /// </summary>
        [XmlElement("order_no")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 平台面试订单号，由AI面试系统生成，与out_biz_no一对一关联。
        /// </summary>
        [XmlElement("out_biz_no")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 候选人面试的专属链接，短链接。
        /// </summary>
        [XmlElement("shorten_url")]
        public string ShortenUrl { get; set; }

        /// <summary>
        /// 首次邀约成功为 REGISTERED。
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
