using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TransferPaymentBillw Data Structure.
    /// </summary>
    [Serializable]
    public class TransferPaymentBillw : AopObject
    {
        /// <summary>
        /// 账单用户信息
        /// </summary>
        [XmlElement("account_owner")]
        public TransferUserAccountOwnerW AccountOwner { get; set; }

        /// <summary>
        /// 账单金额信息
        /// </summary>
        [XmlElement("bill_amount")]
        public TransferAmountBillW BillAmount { get; set; }

        /// <summary>
        /// 账单提供方
        /// </summary>
        [XmlElement("bill_provide_agency")]
        public string BillProvideAgency { get; set; }

        /// <summary>
        /// 渠道付款参考号
        /// </summary>
        [XmlElement("channel_payment_ref")]
        public string ChannelPaymentRef { get; set; }

        /// <summary>
        /// 渠道代发日期
        /// </summary>
        [XmlElement("channel_remit_time")]
        public string ChannelRemitTime { get; set; }

        /// <summary>
        /// 预计汇款到账日期
        /// </summary>
        [XmlElement("expect_transfer_time")]
        public string ExpectTransferTime { get; set; }

        /// <summary>
        /// 缴费账号
        /// </summary>
        [XmlElement("payment_account_no")]
        public string PaymentAccountNo { get; set; }

        /// <summary>
        /// 缴费截止日期
        /// </summary>
        [XmlElement("payment_expiry_time")]
        public string PaymentExpiryTime { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("payment_items")]
        [XmlArrayItem("transfer_payment_item_w")]
        public List<TransferPaymentItemW> PaymentItems { get; set; }

        /// <summary>
        /// 商品参考会
        /// </summary>
        [XmlElement("reference_goods_id")]
        public string ReferenceGoodsId { get; set; }

        /// <summary>
        /// 代发计算基准日期
        /// </summary>
        [XmlElement("transfer_base_time")]
        public string TransferBaseTime { get; set; }
    }
}
