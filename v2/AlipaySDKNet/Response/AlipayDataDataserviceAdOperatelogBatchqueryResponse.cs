using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDataDataserviceAdOperatelogBatchqueryResponse.
    /// </summary>
    public class AlipayDataDataserviceAdOperatelogBatchqueryResponse : AopResponse
    {
        /// <summary>
        /// 操作记录详情列表
        /// </summary>
        [XmlElement("list")]
        public OperateLogDetailResponse List { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        [XmlElement("pagination")]
        public PageResInfo Pagination { get; set; }
    }
}
