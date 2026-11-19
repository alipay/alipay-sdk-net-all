using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// CustomerIntertradeQueryResponse Data Structure.
    /// </summary>
    [Serializable]
    public class CustomerIntertradeQueryResponse : AopObject
    {
        /// <summary>
        /// 客户BID；未维护时可能不返回。
        /// </summary>
        [XmlElement("bid")]
        public string Bid { get; set; }

        /// <summary>
        /// 官网账号唯一绑定的客户CID。
        /// </summary>
        [XmlElement("cid")]
        public string Cid { get; set; }

        /// <summary>
        /// 客户名称；未维护时可能不返回。
        /// </summary>
        [XmlElement("customer_name")]
        public string CustomerName { get; set; }

        /// <summary>
        /// 蚂蚁身份咨询后保存的经营主体：MYSK为网商（咨询返回B），MYGJ为国际（咨询返回P）；未识别时为空。
        /// </summary>
        [XmlElement("fin_biz_entity")]
        public string FinBizEntity { get; set; }

        /// <summary>
        /// 是否内部结算：0为否，1为是；历史未设置值默认返回0。
        /// </summary>
        [XmlElement("internal_settlement_flag")]
        public long InternalSettlementFlag { get; set; }

        /// <summary>
        /// 已保存的关联方代码；未维护时为空。
        /// </summary>
        [XmlElement("intertrade_ou_code")]
        public string IntertradeOuCode { get; set; }

        /// <summary>
        /// 已保存的关联关系；未维护时为空。
        /// </summary>
        [XmlElement("intertrade_relation")]
        public string IntertradeRelation { get; set; }

        /// <summary>
        /// 以OB身份咨询后保存的关联交易类型；未维护时为空。
        /// </summary>
        [XmlElement("intertrade_type")]
        public string IntertradeType { get; set; }

        /// <summary>
        /// 去除DO/OS前缀后的官网账号。
        /// </summary>
        [XmlElement("passport_id")]
        public string PassportId { get; set; }

        /// <summary>
        /// DOMESTIC为国内，OVERSEAS为海外。
        /// </summary>
        [XmlElement("region")]
        public string Region { get; set; }
    }
}
