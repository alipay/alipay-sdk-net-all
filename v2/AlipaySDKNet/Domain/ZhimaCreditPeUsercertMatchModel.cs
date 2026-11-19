using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ZhimaCreditPeUsercertMatchModel Data Structure.
    /// </summary>
    [Serializable]
    public class ZhimaCreditPeUsercertMatchModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("cert_no_list")]
        [XmlArrayItem("string")]
        public List<string> CertNoList { get; set; }

        /// <summary>
        /// 用户在商家小程序登录的手机号，后续预约使用同一号码
        /// </summary>
        [XmlElement("mobile_no")]
        public string MobileNo { get; set; }
    }
}
