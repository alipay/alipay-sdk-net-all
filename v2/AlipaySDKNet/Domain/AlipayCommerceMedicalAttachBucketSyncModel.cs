using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalAttachBucketSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalAttachBucketSyncModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("hdf_attachments")]
        [XmlArrayItem("hdf_attachment")]
        public List<HdfAttachment> HdfAttachments { get; set; }
    }
}
