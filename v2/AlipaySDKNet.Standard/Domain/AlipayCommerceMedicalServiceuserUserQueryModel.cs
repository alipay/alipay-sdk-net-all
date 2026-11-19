using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalServiceuserUserQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalServiceuserUserQueryModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("hdf_user_list")]
        [XmlArrayItem("string")]
        public List<string> HdfUserList { get; set; }
    }
}
