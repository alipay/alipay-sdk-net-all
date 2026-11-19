using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOverseasTransferCertifyResponse.
    /// </summary>
    public class AlipayOverseasTransferCertifyResponse : AopResponse
    {
        /// <summary>
        /// true代表有可用收款方式 false代表无可用收款方式
        /// </summary>
        [XmlElement("has_collection_method")]
        public string HasCollectionMethod { get; set; }

        /// <summary>
        /// 是否有默认卡
        /// </summary>
        [XmlElement("has_default_card")]
        public string HasDefaultCard { get; set; }

        /// <summary>
        /// 透传信息
        /// </summary>
        [XmlElement("pass_through_info")]
        public string PassThroughInfo { get; set; }

        /// <summary>
        /// 用于透传主站错误码描述
        /// </summary>
        [XmlElement("result_msg")]
        public string ResultMsg { get; set; }
    }
}
