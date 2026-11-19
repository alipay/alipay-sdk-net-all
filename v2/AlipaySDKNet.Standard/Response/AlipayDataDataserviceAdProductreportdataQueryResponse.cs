using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDataDataserviceAdProductreportdataQueryResponse.
    /// </summary>
    public class AlipayDataDataserviceAdProductreportdataQueryResponse : AopResponse
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("data_list")]
        [XmlArrayItem("ad_report_product_data_detail")]
        public List<AdReportProductDataDetail> DataList { get; set; }

        /// <summary>
        /// 分页查询的记录总条数
        /// </summary>
        [XmlElement("total")]
        public long Total { get; set; }
    }
}
