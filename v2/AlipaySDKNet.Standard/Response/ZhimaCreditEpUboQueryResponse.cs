using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCreditEpUboQueryResponse.
    /// </summary>
    public class ZhimaCreditEpUboQueryResponse : AopResponse
    {
        /// <summary>
        /// 数据明细
        /// </summary>
        [XmlElement("data")]
        public EpUboResult Data { get; set; }

        /// <summary>
        /// 查得标记
        /// </summary>
        [XmlElement("data_found")]
        public bool DataFound { get; set; }
    }
}
