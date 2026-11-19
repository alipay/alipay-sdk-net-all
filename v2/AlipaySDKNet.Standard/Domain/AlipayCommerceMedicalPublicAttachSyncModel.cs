using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalPublicAttachSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalPublicAttachSyncModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("file_path_list")]
        [XmlArrayItem("string")]
        public List<string> FilePathList { get; set; }
    }
}
