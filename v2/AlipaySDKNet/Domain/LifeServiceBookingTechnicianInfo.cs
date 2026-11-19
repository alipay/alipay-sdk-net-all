using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// LifeServiceBookingTechnicianInfo Data Structure.
    /// </summary>
    [Serializable]
    public class LifeServiceBookingTechnicianInfo : AopObject
    {
        /// <summary>
        /// 手艺人名称
        /// </summary>
        [XmlElement("technician_name")]
        public string TechnicianName { get; set; }
    }
}
