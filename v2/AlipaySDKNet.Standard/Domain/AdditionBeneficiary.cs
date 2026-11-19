using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AdditionBeneficiary Data Structure.
    /// </summary>
    [Serializable]
    public class AdditionBeneficiary : AopObject
    {
        /// <summary>
        /// 收款人信息
        /// </summary>
        [XmlElement("beneficiary")]
        public TransferUserBeneficiaryW Beneficiary { get; set; }

        /// <summary>
        /// 付款人信息
        /// </summary>
        [XmlElement("payer")]
        public TransferUserPayerW Payer { get; set; }

        /// <summary>
        /// 缴费账单信息
        /// </summary>
        [XmlElement("payment_bill")]
        public TransferPaymentBillw PaymentBill { get; set; }

        /// <summary>
        /// transfer_from_region info
        /// </summary>
        [XmlElement("transfer_from_region")]
        public string TransferFromRegion { get; set; }

        /// <summary>
        /// transfer_purpose info
        /// </summary>
        [XmlElement("transfer_purpose")]
        public string TransferPurpose { get; set; }

        /// <summary>
        /// transfer_reference
        /// </summary>
        [XmlElement("transfer_reference")]
        public string TransferReference { get; set; }

        /// <summary>
        /// transfer_to_Region
        /// </summary>
        [XmlElement("transfer_to_region")]
        public string TransferToRegion { get; set; }
    }
}
