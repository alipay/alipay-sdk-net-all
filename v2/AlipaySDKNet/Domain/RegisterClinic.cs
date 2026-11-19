using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterClinic Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterClinic : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("number_list")]
        [XmlArrayItem("register_number")]
        public List<RegisterNumber> NumberList { get; set; }

        /// <summary>
        /// 预约时间 yyyy-MM-dd
        /// </summary>
        [XmlElement("register_date")]
        public string RegisterDate { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("register_id_list")]
        [XmlArrayItem("string")]
        public List<string> RegisterIdList { get; set; }

        /// <summary>
        /// 周几, 周一
        /// </summary>
        [XmlElement("weekday")]
        public string Weekday { get; set; }
    }
}
