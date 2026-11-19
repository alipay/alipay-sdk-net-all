using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// VoucherNode Data Structure.
    /// </summary>
    [Serializable]
    public class VoucherNode : AopObject
    {
        /// <summary>
        /// 额度
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 终级大奖的奖品id
        /// </summary>
        [XmlElement("award_id")]
        public string AwardId { get; set; }

        /// <summary>
        /// 奖品规则
        /// </summary>
        [XmlElement("award_rule")]
        public string AwardRule { get; set; }

        /// <summary>
        /// 奖品类型
        /// </summary>
        [XmlElement("award_type")]
        public string AwardType { get; set; }

        /// <summary>
        /// 活动id
        /// </summary>
        [XmlElement("camp_id")]
        public string CampId { get; set; }

        /// <summary>
        /// 打卡次数
        /// </summary>
        [XmlElement("check_number")]
        public long CheckNumber { get; set; }

        /// <summary>
        /// 总计需要打卡次数
        /// </summary>
        [XmlElement("cost_quantity")]
        public long CostQuantity { get; set; }

        /// <summary>
        /// 自定义跳转链接
        /// </summary>
        [XmlElement("customize_action_url")]
        public string CustomizeActionUrl { get; set; }

        /// <summary>
        /// 券描述
        /// </summary>
        [XmlElement("description")]
        public string Description { get; set; }

        /// <summary>
        /// 是否已领取
        /// </summary>
        [XmlElement("has_apply")]
        public bool HasApply { get; set; }

        /// <summary>
        /// 是否有预算 有:true 无:false
        /// </summary>
        [XmlElement("has_budget")]
        public bool HasBudget { get; set; }

        /// <summary>
        /// 是否已打卡
        /// </summary>
        [XmlElement("has_check_in")]
        public bool HasCheckIn { get; set; }

        /// <summary>
        /// 跳转url
        /// </summary>
        [XmlElement("jump_url")]
        public string JumpUrl { get; set; }

        /// <summary>
        /// 奖品id
        /// </summary>
        [XmlElement("prize_id")]
        public string PrizeId { get; set; }

        /// <summary>
        /// 奖品类型
        /// </summary>
        [XmlElement("prize_type")]
        public string PrizeType { get; set; }

        /// <summary>
        /// 抽奖地址
        /// </summary>
        [XmlElement("raffle_url")]
        public string RaffleUrl { get; set; }

        /// <summary>
        /// 推荐领奖一阶段流水id
        /// </summary>
        [XmlElement("receive_order_id")]
        public string ReceiveOrderId { get; set; }

        /// <summary>
        /// 兑换码
        /// </summary>
        [XmlElement("redeem_code")]
        public string RedeemCode { get; set; }

        /// <summary>
        /// 关联业务id，如打卡点ID，进度id，需要保障唯一性，同一个业务id下的券只能有一个
        /// </summary>
        [XmlElement("rel_biz_id")]
        public string RelBizId { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [XmlElement("unit")]
        public string Unit { get; set; }

        /// <summary>
        /// 用户是否可领取
        /// </summary>
        [XmlElement("user_can_apply")]
        public bool UserCanApply { get; set; }

        /// <summary>
        /// 券图片url
        /// </summary>
        [XmlElement("voucher_image_url")]
        public string VoucherImageUrl { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        [XmlElement("voucher_name")]
        public string VoucherName { get; set; }

        /// <summary>
        /// 券id
        /// </summary>
        [XmlElement("voucher_template_id")]
        public string VoucherTemplateId { get; set; }

        /// <summary>
        /// 领券toast图片
        /// </summary>
        [XmlElement("voucher_toast_image")]
        public string VoucherToastImage { get; set; }

        /// <summary>
        /// 领券toast标题
        /// </summary>
        [XmlElement("voucher_toast_title")]
        public string VoucherToastTitle { get; set; }

        /// <summary>
        /// 领券toast文案
        /// </summary>
        [XmlElement("voucher_toast_word")]
        public string VoucherToastWord { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        [XmlElement("voucher_type")]
        public string VoucherType { get; set; }
    }
}
