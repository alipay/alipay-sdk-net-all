using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceCarboninclusionGreenbehaviorQueryResponse.
    /// </summary>
    public class AlipayCommerceCarboninclusionGreenbehaviorQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("behavior_list")]
        [XmlArrayItem("open_api_green_behavior_item")]
        public List<OpenApiGreenBehaviorItem> BehaviorList { get; set; }

        /// <summary>
        /// 下一页游标信息
        /// </summary>
        [XmlElement("next_page_token")]
        public string NextPageToken { get; set; }
    }
}
