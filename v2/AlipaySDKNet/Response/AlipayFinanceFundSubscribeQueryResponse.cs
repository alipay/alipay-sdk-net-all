using System;
using System.Xml.Serialization;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayFinanceFundSubscribeQueryResponse.
    /// </summary>
    public class AlipayFinanceFundSubscribeQueryResponse : AopResponse
    {
        /// <summary>
        /// 展示内容
        /// </summary>
        [XmlElement("display_item")]
        public HudMarketItem DisplayItem { get; set; }
    }
}
