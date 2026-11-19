using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// HudMarketItem Data Structure.
    /// </summary>
    [Serializable]
    public class HudMarketItem : AopObject
    {
        /// <summary>
        /// 带符号涨跌幅文本，如 +1.23%、-0.45%；取不到时为 ""
        /// </summary>
        [XmlElement("change_rate_text")]
        public string ChangeRateText { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [XmlElement("data_time")]
        public string DataTime { get; set; }

        /// <summary>
        /// 标的编码
        /// </summary>
        [XmlElement("item_code")]
        public string ItemCode { get; set; }

        /// <summary>
        /// （行情上游名称优先于订阅名称）
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 现价 / 基金净值文本，如4060.97；取不到行情时为 ""；单位为元
        /// </summary>
        [XmlElement("price_text")]
        public string PriceText { get; set; }

        /// <summary>
        /// UP（涨跌幅>0）/ DOWN（<0）/ FLAT（缺值或 =0）
        /// </summary>
        [XmlElement("trend")]
        public string Trend { get; set; }

        /// <summary>
        /// STOCK  / FUND
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
