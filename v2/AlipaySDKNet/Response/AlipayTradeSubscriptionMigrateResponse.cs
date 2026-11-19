using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayTradeSubscriptionMigrateResponse.
    /// </summary>
    public class AlipayTradeSubscriptionMigrateResponse : AopResponse
    {
        /// <summary>
        /// 待迁移的协议号
        /// </summary>
        [XmlElement("agreement_no")]
        public string AgreementNo { get; set; }

        /// <summary>
        /// 迁移状态，若校验通过则返回迁移中
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }
    }
}
