using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PayrcvReceiveApplyPageOpenApiDTO Data Structure.
    /// </summary>
    [Serializable]
    public class PayrcvReceiveApplyPageOpenApiDTO : AopObject
    {
        /// <summary>
        /// 当前页数
        /// </summary>
        [XmlElement("current_page")]
        public string CurrentPage { get; set; }

        /// <summary>
        /// 收款申请单信息openapi
        /// </summary>
        [XmlArray("datas")]
        [XmlArrayItem("payrcv_receive_apply_open_api_d_t_o")]
        public List<PayrcvReceiveApplyOpenApiDTO> Datas { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        [XmlElement("page_size")]
        public string PageSize { get; set; }

        /// <summary>
        /// 数据总条数
        /// </summary>
        [XmlElement("total_count")]
        public string TotalCount { get; set; }
    }
}
