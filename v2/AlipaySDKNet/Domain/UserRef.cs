using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// UserRef Data Structure.
    /// </summary>
    [Serializable]
    public class UserRef : AopObject
    {
        /// <summary>
        /// 好大夫用户id
        /// </summary>
        [XmlElement("hdf_user")]
        public string HdfUser { get; set; }

        /// <summary>
        /// 2090用户
        /// </summary>
        [XmlElement("health_user")]
        public string HealthUser { get; set; }
    }
}
