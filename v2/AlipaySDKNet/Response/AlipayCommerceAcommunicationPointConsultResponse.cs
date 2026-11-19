using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceAcommunicationPointConsultResponse.
    /// </summary>
    public class AlipayCommerceAcommunicationPointConsultResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("asset_consult_infos")]
        [XmlArrayItem("top_up_point_asset_info")]
        public List<TopUpPointAssetInfo> AssetConsultInfos { get; set; }
    }
}
