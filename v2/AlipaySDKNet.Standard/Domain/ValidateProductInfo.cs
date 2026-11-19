using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// ValidateProductInfo Data Structure.
    /// </summary>
    [Serializable]
    public class ValidateProductInfo : AopObject
    {
        /// <summary>
        /// 人脸、法人人脸产品成功时必返，人脸比对分数；取值范围和精度以产品约定为准
        /// </summary>
        [XmlElement("face_score")]
        public long FaceScore { get; set; }

        /// <summary>
        /// 法人人脸产品成功时必返
        /// </summary>
        [XmlElement("legal_person_cert_no")]
        public string LegalPersonCertNo { get; set; }

        /// <summary>
        /// 法人人脸产品成功时必返，法人证件类型；当前初始化仅接收法人身份证，因此为 ID_CARD
        /// </summary>
        [XmlElement("legal_person_cert_type")]
        public string LegalPersonCertType { get; set; }

        /// <summary>
        /// 法人人脸产品成功时必返，法人姓名
        /// </summary>
        [XmlElement("legal_person_name")]
        public string LegalPersonName { get; set; }

        /// <summary>
        /// 短信产品成功时必返，手机号脱敏
        /// </summary>
        [XmlElement("mobile_no")]
        public string MobileNo { get; set; }

        /// <summary>
        /// 必返，核身成功的产品名称
        /// </summary>
        [XmlElement("product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 短信产品成功时必返，短信验证码，使用字符串保留前导零
        /// </summary>
        [XmlElement("sms_code")]
        public string SmsCode { get; set; }
    }
}
