using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechOceanbaseObglobalCustomerintertradeQueryResponse.
    /// </summary>
    public class AnttechOceanbaseObglobalCustomerintertradeQueryResponse : AopResponse
    {
        /// <summary>
        /// 按官网账号及站点返回的单个客户对象，不是列表。无有效客户或业务失败时为空或不返回。只读取已落库的信息，不触发咨询、更新或通知。
        /// </summary>
        [XmlElement("result")]
        public CustomerIntertradeQueryResponse Result { get; set; }
    }
}
