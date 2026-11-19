using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CashbackDeliveryPlanVO Data Structure.
    /// </summary>
    [Serializable]
    public class CashbackDeliveryPlanVO : AopObject
    {
        /// <summary>
        /// banner主图链接
        /// </summary>
        [XmlElement("banner_image")]
        public string BannerImage { get; set; }

        /// <summary>
        /// 品牌banner展示名称
        /// </summary>
        [XmlElement("banner_title")]
        public string BannerTitle { get; set; }

        /// <summary>
        /// 上刊点位/非上刊点位
        /// </summary>
        [XmlElement("biz_position_type")]
        public string BizPositionType { get; set; }

        /// <summary>
        /// 品牌ID
        /// </summary>
        [XmlElement("brand_id")]
        public string BrandId { get; set; }

        /// <summary>
        /// 品牌logo链接
        /// </summary>
        [XmlElement("brand_logo")]
        public string BrandLogo { get; set; }

        /// <summary>
        /// 品牌名称
        /// </summary>
        [XmlElement("brand_name")]
        public string BrandName { get; set; }

        /// <summary>
        /// 行动按钮文案
        /// </summary>
        [XmlElement("button_text")]
        public string ButtonText { get; set; }

        /// <summary>
        /// 返现活动code
        /// </summary>
        [XmlElement("campaign_code")]
        public string CampaignCode { get; set; }

        /// <summary>
        /// 返现比例 0.1=10%
        /// </summary>
        [XmlElement("cashback_rate")]
        public string CashbackRate { get; set; }

        /// <summary>
        /// 城市覆盖列表
        /// </summary>
        [XmlElement("city_coverage_list")]
        public string CityCoverageList { get; set; }

        /// <summary>
        /// 城市覆盖类型
        /// </summary>
        [XmlElement("city_coverage_type")]
        public string CityCoverageType { get; set; }

        /// <summary>
        /// 数据配置源 触享同步/凯旋门
        /// </summary>
        [XmlElement("config_source")]
        public string ConfigSource { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        [XmlElement("config_status")]
        public string ConfigStatus { get; set; }

        /// <summary>
        /// 副本审核ID
        /// </summary>
        [XmlElement("copy_audit_id")]
        public string CopyAuditId { get; set; }

        /// <summary>
        /// 人群覆盖类型
        /// </summary>
        [XmlElement("crowd_coverage_type")]
        public string CrowdCoverageType { get; set; }

        /// <summary>
        /// 覆盖人群ID
        /// </summary>
        [XmlElement("crowd_package_id")]
        public string CrowdPackageId { get; set; }

        /// <summary>
        /// 投放形式
        /// </summary>
        [XmlElement("delivery_form")]
        public string DeliveryForm { get; set; }

        /// <summary>
        /// 投放类型
        /// </summary>
        [XmlElement("delivery_type")]
        public string DeliveryType { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [XmlElement("end_time")]
        public string EndTime { get; set; }

        /// <summary>
        /// 疲劳度配置
        /// </summary>
        [XmlElement("fatigue_control_config")]
        public string FatigueControlConfig { get; set; }

        /// <summary>
        /// 资金预算配置信息
        /// </summary>
        [XmlElement("fund_config")]
        public string FundConfig { get; set; }

        /// <summary>
        /// 我的好礼权益描述
        /// </summary>
        [XmlElement("gift_desc")]
        public string GiftDesc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [XmlElement("gmt_create")]
        public string GmtCreate { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [XmlElement("gmt_modified")]
        public string GmtModified { get; set; }

        /// <summary>
        /// 投放计划ID
        /// </summary>
        [XmlElement("id")]
        public string Id { get; set; }

        /// <summary>
        /// 外部业务 ID，即触享计划 ID
        /// </summary>
        [XmlElement("out_biz_id")]
        public string OutBizId { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        [XmlElement("out_link")]
        public string OutLink { get; set; }

        /// <summary>
        /// 跳转链接类型
        /// </summary>
        [XmlElement("out_link_type")]
        public string OutLinkType { get; set; }

        /// <summary>
        /// 投放计划名称
        /// </summary>
        [XmlElement("plan_name")]
        public string PlanName { get; set; }

        /// <summary>
        /// banner优先级，数字越大优先级越高
        /// </summary>
        [XmlElement("priority")]
        public long Priority { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [XmlElement("start_time")]
        public string StartTime { get; set; }

        /// <summary>
        /// 子状态
        /// </summary>
        [XmlElement("sub_status")]
        public string SubStatus { get; set; }

        /// <summary>
        /// 白名单验证名单，逗号分隔
        /// </summary>
        [XmlElement("white_list_user")]
        public string WhiteListUser { get; set; }

        /// <summary>
        /// 无界计划ID
        /// </summary>
        [XmlElement("wujie_plan_id")]
        public string WujiePlanId { get; set; }
    }
}
