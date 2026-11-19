using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// RegisterFilterItem Data Structure.
    /// </summary>
    [Serializable]
    public class RegisterFilterItem : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("district_code_list")]
        [XmlArrayItem("string")]
        public List<string> DistrictCodeList { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("hospital_level")]
        [XmlArrayItem("string")]
        public List<string> HospitalLevel { get; set; }
    }
}
