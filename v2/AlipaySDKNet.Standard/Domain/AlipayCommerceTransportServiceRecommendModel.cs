using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceTransportServiceRecommendModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceTransportServiceRecommendModel : AopObject
    {
        /// <summary>
        /// 卡号，选填。未传或未查到不影响按issue_id推荐；issue_id与card_no至少传一项。
        /// </summary>
        [XmlElement("card_no")]
        public string CardNo { get; set; }

        /// <summary>
        /// 华为卡发行方标识，优先用于识别卡类型；卡号用于补查用户信息。未传时按卡号识别。
        /// </summary>
        [XmlElement("issue_id")]
        public string IssueId { get; set; }

        /// <summary>
        /// SM2 C1C3C2 加密的经纬度（经度,纬度），Base64 编码，须与 location_key_id 同时传入
        /// </summary>
        [XmlElement("location_ciphertext")]
        public string LocationCiphertext { get; set; }

        /// <summary>
        /// 经纬度密文使用的公钥版本，须与location_ciphertext同时传入
        /// </summary>
        [XmlElement("location_key_id")]
        public string LocationKeyId { get; set; }

        /// <summary>
        /// 本月乘车金额，字符串，单位元
        /// </summary>
        [XmlElement("mtd_amount")]
        public string MtdAmount { get; set; }

        /// <summary>
        /// 商户请求号
        /// </summary>
        [XmlElement("out_request_no")]
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 站点名称
        /// </summary>
        [XmlElement("station")]
        public string Station { get; set; }

        /// <summary>
        /// 近期乘车记录列表，最多100条
        /// </summary>
        [XmlArray("travel_log_list")]
        [XmlArrayItem("transport_service_recommend_travel_log")]
        public List<TransportServiceRecommendTravelLog> TravelLogList { get; set; }
    }
}
