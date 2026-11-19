using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalPublicAttachSyncResponse.
    /// </summary>
    public class AlipayCommerceMedicalPublicAttachSyncResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("file_path_list")]
        [XmlArrayItem("string")]
        public List<string> FilePathList { get; set; }
    }
}
