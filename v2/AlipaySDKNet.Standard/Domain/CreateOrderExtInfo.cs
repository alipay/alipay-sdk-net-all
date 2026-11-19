using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CreateOrderExtInfo Data Structure.
    /// </summary>
    [Serializable]
    public class CreateOrderExtInfo : AopObject
    {
        /// <summary>
        /// 硬件设备检测场景需要在创单时传入阿福应用id
        /// </summary>
        [XmlElement("afu_app_id")]
        public string AfuAppId { get; set; }
    }
}
