using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDataDataserviceAdProductreportdataQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDataDataserviceAdProductreportdataQueryModel : AopObject
    {
        /// <summary>
        /// 数据维度x商品，为空时接口返回单商品维度数据。
        /// </summary>
        [XmlElement("ad_level")]
        public string AdLevel { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("conv_code_list")]
        [XmlArrayItem("string")]
        public List<string> ConvCodeList { get; set; }

        /// <summary>
        /// 转化时间归因：将广告带来的转化数据统计到广告转化发生（或广告转化回传）时间； 计费时间归因：将广告带来的转化数据统计到广告计费对应的事件（点击或曝光）发生时间; 【默认转化时间归因】
        /// </summary>
        [XmlElement("conv_time_join_rule")]
        public string ConvTimeJoinRule { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("creative_id_list")]
        [XmlArrayItem("string")]
        public List<string> CreativeIdList { get; set; }

        /// <summary>
        /// 分页查询的页码从1开始。
        /// </summary>
        [XmlElement("current")]
        public long Current { get; set; }

        /// <summary>
        /// 数据查询结束时间；汇总和分天查询时间范围不能大于7天，分时查询为1天；时间格式：yyyyMMdd【最大时间-最小时间<=7时间左闭右闭】
        /// </summary>
        [XmlElement("end_date")]
        public string EndDate { get; set; }

        /// <summary>
        /// 商品分析报表类型
        /// </summary>
        [XmlElement("entity_data_type")]
        public string EntityDataType { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("entity_library_id_list")]
        [XmlArrayItem("string")]
        public List<string> EntityLibraryIdList { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("entity_no_list")]
        [XmlArrayItem("string")]
        public List<string> EntityNoList { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("group_id_list")]
        [XmlArrayItem("string")]
        public List<string> GroupIdList { get; set; }

        /// <summary>
        /// 分页查询时每页返回数据条数，按明细汇总时按时间倒序。
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("plan_id_list")]
        [XmlArrayItem("string")]
        public List<string> PlanIdList { get; set; }

        /// <summary>
        /// 商家标识,在广告投放平台获取。
        /// </summary>
        [XmlElement("principal_tag")]
        public string PrincipalTag { get; set; }

        /// <summary>
        /// 数据汇总方式：汇总/明细分天/明细分小时。
        /// </summary>
        [XmlElement("query_type")]
        public string QueryType { get; set; }

        /// <summary>
        /// 接口出参是否透出转化指标数据，默认true。
        /// </summary>
        [XmlElement("show_conv_data")]
        public bool ShowConvData { get; set; }

        /// <summary>
        /// 数据查询开始时间；汇总和分天查询时间范围不能大于7天,分时为1天；时间格式：yyyyMMdd
        /// </summary>
        [XmlElement("start_date")]
        public string StartDate { get; set; }
    }
}
