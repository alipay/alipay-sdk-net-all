using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// PayBillInfo Data Structure.
    /// </summary>
    [Serializable]
    public class PayBillInfo : AopObject
    {
        /// <summary>
        /// 本次剩余应付，即动态尾款金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("bill_amount")]
        public string BillAmount { get; set; }

        /// <summary>
        /// 消费总额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("bill_total_amount")]
        public string BillTotalAmount { get; set; }

        /// <summary>
        /// 买单来源或业务类型。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("order_source")]
        public string OrderSource { get; set; }

        /// <summary>
        /// 买单共省金额。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("total_discount_amount")]
        public string TotalDiscountAmount { get; set; }

        /// <summary>
        /// 用户总实付，即本次新购券实付加尾款。货币单位固定为"CNY"。
        /// </summary>
        [XmlElement("user_pay_amount")]
        public string UserPayAmount { get; set; }
    }
}
