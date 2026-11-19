using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayDataDataserviceAdcampaignPlanBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayDataDataserviceAdcampaignPlanBatchqueryModel : AopObject
    {
        /// <summary>
        /// 计费方式
        /// </summary>
        [XmlArray("charge_type_list")]
        [XmlArrayItem("string")]
        public List<string> ChargeTypeList { get; set; }

        /// <summary>
        /// 当前页（最小为1）
        /// </summary>
        [XmlElement("current")]
        public long Current { get; set; }

        /// <summary>
        /// 按投放模式筛选：手动模式/自动模式，不传查全部
        /// </summary>
        [XmlElement("delivery_mode")]
        public string DeliveryMode { get; set; }

        /// <summary>
        /// 一级营销目标code（如要查询当前场景下所有数据，入参为‘ALL’字段）
        /// </summary>
        [XmlElement("first_market_target_code")]
        public string FirstMarketTargetCode { get; set; }

        /// <summary>
        /// 二级营销目标code（不传时查询全量）
        /// </summary>
        [XmlElement("market_target_code")]
        public string MarketTargetCode { get; set; }

        /// <summary>
        /// 修改结束时间，用于通过修改时间筛选
        /// </summary>
        [XmlElement("modify_end_time")]
        public string ModifyEndTime { get; set; }

        /// <summary>
        /// 修改开始时间，用于通过修改时间筛选
        /// </summary>
        [XmlElement("modify_start_time")]
        public string ModifyStartTime { get; set; }

        /// <summary>
        /// 每页数量[1,100]闭区间单页最大值限制
        /// </summary>
        [XmlElement("page_size")]
        public long PageSize { get; set; }

        /// <summary>
        /// 计划状态
        /// </summary>
        [XmlArray("plan_status_list")]
        [XmlArrayItem("string")]
        public List<string> PlanStatusList { get; set; }

        /// <summary>
        /// 商家tag
        /// </summary>
        [XmlElement("principal_tag")]
        public string PrincipalTag { get; set; }

        /// <summary>
        /// 场景code
        /// </summary>
        [XmlElement("scene_code")]
        public string SceneCode { get; set; }

        /// <summary>
        /// 搜索关键词(支持计划id/名称模糊搜索)
        /// </summary>
        [XmlElement("search_keywords")]
        public string SearchKeywords { get; set; }

        /// <summary>
        /// 计划子状态。2-表示计划不在投放时间段。仅在计划状态为有效的情况下透出
        /// </summary>
        [XmlElement("sub_status")]
        public string SubStatus { get; set; }
    }
}
