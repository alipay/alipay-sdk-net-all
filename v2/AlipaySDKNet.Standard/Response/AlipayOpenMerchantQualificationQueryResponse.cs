using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Aop.Api.Domain;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayOpenMerchantQualificationQueryResponse.
    /// </summary>
    public class AlipayOpenMerchantQualificationQueryResponse : AopResponse
    {
        /// <summary>
        /// 1：未认证 3: 已认证 5:清退 6:作废
        /// </summary>
        [XmlElement("auth_status")]
        public string AuthStatus { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("brand_infos")]
        [XmlArrayItem("brand_info_item")]
        public List<BrandInfoItem> BrandInfos { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("certificates")]
        [XmlArrayItem("certificate_info_item")]
        public List<CertificateInfoItem> Certificates { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("contact_persons")]
        [XmlArrayItem("merchant_contac_info")]
        public List<MerchantContacInfo> ContactPersons { get; set; }

        /// <summary>
        /// 法定代表人姓名
        /// </summary>
        [XmlElement("legal_person")]
        public string LegalPerson { get; set; }

        /// <summary>
        /// 商户类目编码（叶子级）
        /// </summary>
        [XmlElement("mcc_code")]
        public string MccCode { get; set; }

        /// <summary>
        /// 类目名称
        /// </summary>
        [XmlElement("mcc_name")]
        public string MccName { get; set; }

        /// <summary>
        /// 企业全称（法律主体名称）
        /// </summary>
        [XmlElement("merchant_name")]
        public string MerchantName { get; set; }
    }
}
