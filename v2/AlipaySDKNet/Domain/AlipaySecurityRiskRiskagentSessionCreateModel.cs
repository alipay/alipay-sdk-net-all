using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipaySecurityRiskRiskagentSessionCreateModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipaySecurityRiskRiskagentSessionCreateModel : AopObject
    {
        /// <summary>
        /// 动作详情,如研判分析、外呼预警、追金、处置
        /// </summary>
        [XmlElement("action_context")]
        public string ActionContext { get; set; }

        /// <summary>
        /// 动作类型;group_analysis=团伙研判(灵矍 用);analysis/waihu/zhuijin/punish 为 淘天 动作类型列表。不传灵矍 可能 Closed
        /// </summary>
        [XmlElement("action_type")]
        public string ActionType { get; set; }

        /// <summary>
        /// 联防联控码,固定 lflk
        /// </summary>
        [XmlElement("business_code")]
        public string BusinessCode { get; set; }

        /// <summary>
        /// 业务场景,如 jituan / taotian
        /// </summary>
        [XmlElement("business_scene")]
        public string BusinessScene { get; set; }

        /// <summary>
        /// 交互发生时间 YYYY-MM-DD HH:MM:SS,可选
        /// </summary>
        [XmlElement("gmt_occur")]
        public string GmtOccur { get; set; }

        /// <summary>
        /// 主对象值;main_id_type=zfb_user_id_list 时多个 2088 uid 用逗号分隔
        /// </summary>
        [XmlElement("main_id")]
        public string MainId { get; set; }

        /// <summary>
        /// 主对象类型;支付宝 id zfb_user_id / 多账户列表 zfb_user_id_list / 淘宝 id havanaid
        /// </summary>
        [XmlElement("main_id_type")]
        public string MainIdType { get; set; }

        /// <summary>
        /// 咨询详情,如风险咨询、可信保障等
        /// </summary>
        [XmlElement("query_context")]
        public string QueryContext { get; set; }

        /// <summary>
        /// '查询ID'，用于标识一次查询请求的唯一编号
        /// </summary>
        [XmlElement("query_id")]
        public string QueryId { get; set; }

        /// <summary>
        /// 交互属性(agent 全量指令内容)JSON 串;action_type/risk_label/secondary 等已在顶层直读,本字段主要放额外扩展(如第三个账户信息交互)
        /// </summary>
        [XmlElement("query_property")]
        public string QueryProperty { get; set; }

        /// <summary>
        /// 咨询类型;灵矍 区分 risk / analysis / waihu / zhuijin
        /// </summary>
        [XmlElement("query_type")]
        public string QueryType { get; set; }

        /// <summary>
        /// 交互发起人 ID,默认秋濠工号 288xxxxxxxx
        /// </summary>
        [XmlElement("query_user_id")]
        public string QueryUserId { get; set; }

        /// <summary>
        /// 风险类型,可选
        /// </summary>
        [XmlElement("risk_label")]
        public string RiskLabel { get; set; }

        /// <summary>
        /// 次对象值,可选
        /// </summary>
        [XmlElement("secondary_id")]
        public string SecondaryId { get; set; }

        /// <summary>
        /// 次对象类型,可选
        /// </summary>
        [XmlElement("secondary_id_type")]
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// 交易金额 单位是分,可选
        /// </summary>
        [XmlElement("trade_amount")]
        public string TradeAmount { get; set; }

        /// <summary>
        /// 交易号,可选
        /// </summary>
        [XmlElement("trade_no")]
        public string TradeNo { get; set; }
    }
}
