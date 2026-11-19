using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayDataDataservicePrincipalsettlementQueryResponse.
    /// </summary>
    public class AlipayDataDataservicePrincipalsettlementQueryResponse : AopResponse
    {
        /// <summary>
        /// 广告主PID
        /// </summary>
        [XmlElement("advertiser_pid")]
        public string AdvertiserPid { get; set; }

        /// <summary>
        /// 委托人（子户）id
        /// </summary>
        [XmlElement("principal_id")]
        public string PrincipalId { get; set; }

        /// <summary>
        /// 委托人（子户）PID
        /// </summary>
        [XmlElement("principal_pid")]
        public string PrincipalPid { get; set; }

        /// <summary>
        /// 结算金额（元），高精度展示，最高返回7位小数，"type=MONTH"时返回
        /// </summary>
        [XmlElement("settlement_amount")]
        public string SettlementAmount { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("settlement_date_list")]
        [XmlArrayItem("settlement_daily_detail")]
        public List<SettlementDailyDetail> SettlementDateList { get; set; }

        /// <summary>
        /// 结算月份，格式：YYYY-MM
        /// </summary>
        [XmlElement("settlement_month")]
        public string SettlementMonth { get; set; }

        /// <summary>
        /// 查询类型：DAY-天粒度，MONTH-月粒度
        /// </summary>
        [XmlElement("type")]
        public string Type { get; set; }
    }
}
