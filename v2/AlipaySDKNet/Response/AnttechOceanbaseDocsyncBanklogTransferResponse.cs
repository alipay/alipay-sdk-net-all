using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechOceanbaseDocsyncBanklogTransferResponse.
    /// </summary>
    public class AnttechOceanbaseDocsyncBanklogTransferResponse : AopResponse
    {
        /// <summary>
        /// 流水充值结果，true表示充值成功
        /// </summary>
        [XmlElement("result")]
        public bool Result { get; set; }
    }
}
