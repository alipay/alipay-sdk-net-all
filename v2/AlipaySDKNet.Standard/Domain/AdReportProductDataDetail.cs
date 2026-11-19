using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AdReportProductDataDetail Data Structure.
    /// </summary>
    [Serializable]
    public class AdReportProductDataDetail : AopObject
    {
        /// <summary>
        /// 消耗/转化量(单位:元)
        /// </summary>
        [XmlElement("avg_conv_cost")]
        public string AvgConvCost { get; set; }

        /// <summary>
        /// 当query_type=DETAIL时数据汇总时间格式yyyyMMdd；query_type=HOUR时数据汇总时间格式yyyy-MM-dd HH:mm:ss；当按ALL_SUM时该出参非必填
        /// </summary>
        [XmlElement("biz_date")]
        public string BizDate { get; set; }

        /// <summary>
        /// 广告被点击的总次数
        /// </summary>
        [XmlElement("click")]
        public long Click { get; set; }

        /// <summary>
        /// 点击量/展示量(单位:百分比)
        /// </summary>
        [XmlElement("click_rate")]
        public string ClickRate { get; set; }

        /// <summary>
        /// 单元配置的主转化汇总
        /// </summary>
        [XmlElement("conv_result")]
        public string ConvResult { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("conversion_data_list")]
        [XmlArrayItem("ad_report_conversion_data_detail")]
        public List<AdReportConversionDataDetail> ConversionDataList { get; set; }

        /// <summary>
        /// 消耗金额(单位:分)
        /// </summary>
        [XmlElement("cost")]
        public long Cost { get; set; }

        /// <summary>
        /// 消耗金额(单位:元), 当无投放未产生消费数据时，查询数据为空。
        /// </summary>
        [XmlElement("cost_format")]
        public string CostFormat { get; set; }

        /// <summary>
        /// 每次点击的平均价格(单位:元)
        /// </summary>
        [XmlElement("cpc")]
        public string Cpc { get; set; }

        /// <summary>
        /// 千次展示的平均价格(单位:元)。
        /// </summary>
        [XmlElement("cpm")]
        public string Cpm { get; set; }

        /// <summary>
        /// 创意ID
        /// </summary>
        [XmlElement("creative_id")]
        public string CreativeId { get; set; }

        /// <summary>
        /// 创意名称
        /// </summary>
        [XmlElement("creative_name")]
        public string CreativeName { get; set; }

        /// <summary>
        /// 转化量/点击量(单位:百分比)
        /// </summary>
        [XmlElement("cvr")]
        public string Cvr { get; set; }

        /// <summary>
        /// 商品库ID
        /// </summary>
        [XmlElement("entity_library_id")]
        public string EntityLibraryId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [XmlElement("entity_name")]
        public string EntityName { get; set; }

        /// <summary>
        /// 广告投放平台生成的商品ID
        /// </summary>
        [XmlElement("entity_no")]
        public string EntityNo { get; set; }

        /// <summary>
        /// 商品外部ID
        /// </summary>
        [XmlElement("entity_out_id")]
        public string EntityOutId { get; set; }

        /// <summary>
        /// 单元ID
        /// </summary>
        [XmlElement("group_id")]
        public string GroupId { get; set; }

        /// <summary>
        /// 单元名称
        /// </summary>
        [XmlElement("group_name")]
        public string GroupName { get; set; }

        /// <summary>
        /// 广告被展现的总次数
        /// </summary>
        [XmlElement("impression")]
        public long Impression { get; set; }

        /// <summary>
        /// 营销目标名称
        /// </summary>
        [XmlElement("market_target_name")]
        public string MarketTargetName { get; set; }

        /// <summary>
        /// 计划ID
        /// </summary>
        [XmlElement("plan_id")]
        public string PlanId { get; set; }

        /// <summary>
        /// 计划名称
        /// </summary>
        [XmlElement("plan_name")]
        public string PlanName { get; set; }

        /// <summary>
        /// 商家账户
        /// </summary>
        [XmlElement("principal_alipay_account")]
        public string PrincipalAlipayAccount { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        [XmlElement("principal_id")]
        public string PrincipalId { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        [XmlElement("principal_name")]
        public string PrincipalName { get; set; }

        /// <summary>
        /// 商家PID
        /// </summary>
        [XmlElement("principal_pid")]
        public string PrincipalPid { get; set; }
    }
}
