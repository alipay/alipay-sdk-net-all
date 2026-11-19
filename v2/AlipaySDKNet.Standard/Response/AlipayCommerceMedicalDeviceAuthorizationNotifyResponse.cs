using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalDeviceAuthorizationNotifyResponse.
    /// </summary>
    public class AlipayCommerceMedicalDeviceAuthorizationNotifyResponse : AopResponse
    {
        /// <summary>
        /// 平台生成的绑定关系标识；授权成功返回，重复处理返回同值，取消授权返回所处理关系的标识。
        /// </summary>
        [XmlElement("bind_id")]
        public string BindId { get; set; }
    }
}
