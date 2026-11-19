using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// EmployeeDataItem Data Structure.
    /// </summary>
    [Serializable]
    public class EmployeeDataItem : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("fields")]
        [XmlArrayItem("field_list")]
        public List<FieldList> Fields { get; set; }
    }
}
