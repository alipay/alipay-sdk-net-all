using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCreditEpTrustedAddressQueryResponse.
    /// </summary>
    public class ZhimaCreditEpTrustedAddressQueryResponse : AopResponse
    {
        /// <summary>
        /// 数据明细，如果没有匹配记录，则返回空
        /// </summary>
        [XmlElement("data")]
        public TrustedAddrInfo Data { get; set; }

        /// <summary>
        /// 查得标记：true / false
        /// </summary>
        [XmlElement("data_found")]
        public bool DataFound { get; set; }
    }
}
