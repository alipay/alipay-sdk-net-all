using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// VoucherView Data Structure.
    /// </summary>
    [Serializable]
    public class VoucherView : AopObject
    {
        /// <summary>
        /// 满减券优惠面额（元）
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 最高抵扣金额（折扣券，元）
        /// </summary>
        [XmlElement("ceiling_amount")]
        public string CeilingAmount { get; set; }

        /// <summary>
        /// 折扣比例（折扣券），单位是小数
        /// </summary>
        [XmlElement("discount_ratio")]
        public string DiscountRatio { get; set; }

        /// <summary>
        /// 使用门槛金额（元）
        /// </summary>
        [XmlElement("threshold_amount")]
        public string ThresholdAmount { get; set; }

        /// <summary>
        /// 券有效期结束时间
        /// </summary>
        [XmlElement("valid_end")]
        public string ValidEnd { get; set; }

        /// <summary>
        /// 券有效期开始时间
        /// </summary>
        [XmlElement("valid_start")]
        public string ValidStart { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        [XmlElement("voucher_name")]
        public string VoucherName { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        [XmlElement("voucher_status")]
        public string VoucherStatus { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        [XmlElement("voucher_type")]
        public string VoucherType { get; set; }
    }
}
