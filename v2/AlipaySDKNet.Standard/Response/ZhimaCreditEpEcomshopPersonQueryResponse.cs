using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCreditEpEcomshopPersonQueryResponse.
    /// </summary>
    public class ZhimaCreditEpEcomshopPersonQueryResponse : AopResponse
    {
        /// <summary>
        /// 数据明细
        /// </summary>
        [XmlElement("data")]
        public EcomStoreResult Data { get; set; }

        /// <summary>
        /// 查得标记：true / false
        /// </summary>
        [XmlElement("data_found")]
        public bool DataFound { get; set; }
    }
}
