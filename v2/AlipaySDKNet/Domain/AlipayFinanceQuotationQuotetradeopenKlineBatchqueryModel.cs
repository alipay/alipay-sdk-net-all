using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayFinanceQuotationQuotetradeopenKlineBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayFinanceQuotationQuotetradeopenKlineBatchqueryModel : AopObject
    {
        /// <summary>
        /// 查询结束时间，Unix 毫秒时间戳；可精确指定分钟 K 线的时间范围
        /// </summary>
        [XmlElement("end")]
        public long End { get; set; }

        /// <summary>
        /// K线周期，对应行情协议枚举名称；不传默认P_Day1
        /// </summary>
        [XmlElement("period")]
        public string Period { get; set; }

        /// <summary>
        /// 复权方式，对应行情协议枚举名称；不传默认SplitNone
        /// </summary>
        [XmlElement("split")]
        public string Split { get; set; }

        /// <summary>
        /// 查询开始时间，Unix 毫秒时间戳；可精确指定分钟 K 线的时间范围
        /// </summary>
        [XmlElement("start")]
        public long Start { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("symbols")]
        [XmlArrayItem("string")]
        public List<string> Symbols { get; set; }
    }
}
