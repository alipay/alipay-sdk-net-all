using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// VirtualDeliverInfoVO Data Structure.
    /// </summary>
    [Serializable]
    public class VirtualDeliverInfoVO : AopObject
    {
        /// <summary>
        /// 虚拟履约方式
        /// </summary>
        [XmlElement("virtual_deliver_method")]
        public string VirtualDeliverMethod { get; set; }

        /// <summary>
        /// 虚拟履约子方式编码
        /// </summary>
        [XmlElement("virtual_deliver_sub_method")]
        public string VirtualDeliverSubMethod { get; set; }

        /// <summary>
        /// 虚拟履约子方式描述
        /// </summary>
        [XmlElement("virtual_deliver_sub_method_description")]
        public string VirtualDeliverSubMethodDescription { get; set; }

        /// <summary>
        /// 虚拟履约值,即用户填写的账号
        /// </summary>
        [XmlElement("virtual_deliver_value")]
        public string VirtualDeliverValue { get; set; }
    }
}
