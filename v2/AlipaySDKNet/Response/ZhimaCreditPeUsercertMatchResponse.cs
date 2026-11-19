using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// ZhimaCreditPeUsercertMatchResponse.
    /// </summary>
    public class ZhimaCreditPeUsercertMatchResponse : AopResponse
    {
        /// <summary>
        /// 仅命中时设置，值为身份证后六位，绝不返回完整证件号。
        /// </summary>
        [XmlElement("cert_no")]
        public string CertNo { get; set; }

        /// <summary>
        /// 是否命中商户提供的证件后六位。
        /// </summary>
        [XmlElement("matched")]
        public bool Matched { get; set; }
    }
}
