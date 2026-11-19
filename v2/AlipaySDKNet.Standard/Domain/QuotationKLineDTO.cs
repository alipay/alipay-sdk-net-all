using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// QuotationKLineDTO Data Structure.
    /// </summary>
    [Serializable]
    public class QuotationKLineDTO : AopObject
    {
        /// <summary>
        /// 成交额：根据证券所属市场，A股单位为人民币元，港股单位为港币元；无数据时为空
        /// </summary>
        [XmlElement("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 收盘价：根据证券所属市场，A股单位为人民币元，港股单位为港币元
        /// </summary>
        [XmlElement("close")]
        public string Close { get; set; }

        /// <summary>
        /// K线时间，Unix 毫秒时间戳；日K和分钟K均保留原始时间。
        /// </summary>
        [XmlElement("date")]
        public long Date { get; set; }

        /// <summary>
        /// 最高价：根据证券所属市场，A股单位为人民币元，港股单位为港币元
        /// </summary>
        [XmlElement("high")]
        public string High { get; set; }

        /// <summary>
        /// 最低价：根据证券所属市场，A股单位为人民币元，港股单位为港币元
        /// </summary>
        [XmlElement("low")]
        public string Low { get; set; }

        /// <summary>
        /// 开盘价：根据证券所属市场，A股单位为人民币元，港股单位为港币元
        /// </summary>
        [XmlElement("open")]
        public string Open { get; set; }

        /// <summary>
        /// 前一交易日收盘价：根据证券所属市场，A股单位为人民币元，港股单位为港币元；无数据时为空
        /// </summary>
        [XmlElement("previous_close")]
        public string PreviousClose { get; set; }

        /// <summary>
        /// 证券唯一编码，格式为证券代码.市场，例如600519.SH
        /// </summary>
        [XmlElement("symbol")]
        public string Symbol { get; set; }

        /// <summary>
        /// 成交量：单位为股；无数据时为空
        /// </summary>
        [XmlElement("volume")]
        public string Volume { get; set; }
    }
}
