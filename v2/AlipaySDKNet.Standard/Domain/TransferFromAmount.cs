using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// TransferFromAmount Data Structure.
    /// </summary>
    [Serializable]
    public class TransferFromAmount : AopObject
    {
        /// <summary>
        /// 3-letter currency code, refer to ISO 4217 Standard currency alphabetic code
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
