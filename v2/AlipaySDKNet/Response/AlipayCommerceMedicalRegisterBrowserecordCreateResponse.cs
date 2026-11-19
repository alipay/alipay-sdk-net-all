using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterBrowserecordCreateResponse.
    /// </summary>
    public class AlipayCommerceMedicalRegisterBrowserecordCreateResponse : AopResponse
    {
        /// <summary>
        /// 挂号浏览记录新增返回属性
        /// </summary>
        [XmlElement("res_prop")]
        public string ResProp { get; set; }
    }
}
