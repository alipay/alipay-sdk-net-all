using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceOperationScantradeReportBatchsendModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceOperationScantradeReportBatchsendModel : AopObject
    {
        /// <summary>
        /// 场景编码，碰开放扫码交易：PENG_OPEN_SCAN
        /// </summary>
        [XmlElement("scene_code")]
        public string SceneCode { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("trade_list")]
        [XmlArrayItem("scan_trade_item")]
        public List<ScanTradeItem> TradeList { get; set; }
    }
}
