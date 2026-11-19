using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TransferAmountPaymentItemQ Data Structure.
    /// </summary>
    [Serializable]
    public class TransferAmountPaymentItemQ : AopObject
    {
        /// <summary>
        /// 币种
        /// </summary>
        [XmlElement("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 金额，对应币种的最小单位，大币种为分，小币种为元
        /// </summary>
        [XmlElement("value")]
        public string Value { get; set; }
    }
}
