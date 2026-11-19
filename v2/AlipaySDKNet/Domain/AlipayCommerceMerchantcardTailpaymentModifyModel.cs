using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMerchantcardTailpaymentModifyModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMerchantcardTailpaymentModifyModel : AopObject
    {
        /// <summary>
        /// 二维码有效时间.单位：小时
        /// </summary>
        [XmlElement("pay_invalid_hours")]
        public long PayInvalidHours { get; set; }

        /// <summary>
        /// 服务描述
        /// </summary>
        [XmlElement("service_desc")]
        public string ServiceDesc { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("service_programs")]
        [XmlArrayItem("life_service_tail_payment_service_program")]
        public List<LifeServiceTailPaymentServiceProgram> ServicePrograms { get; set; }

        /// <summary>
        /// 当尾款核销后需要结算到指定门店的时候，传入该值。
        /// </summary>
        [XmlElement("settle_shop_id")]
        public string SettleShopId { get; set; }

        /// <summary>
        /// 尾款id
        /// </summary>
        [XmlElement("tail_payment_id")]
        public string TailPaymentId { get; set; }

        /// <summary>
        /// 尾款价格，单位元
        /// </summary>
        [XmlElement("tail_payment_order_price_yuan")]
        public string TailPaymentOrderPriceYuan { get; set; }

        /// <summary>
        /// 当main_order_type=MERCHANT的时候必传，传入的值必须是已经开通的类目的三级类目节点code
        /// </summary>
        [XmlElement("third_category_code")]
        public string ThirdCategoryCode { get; set; }
    }
}
