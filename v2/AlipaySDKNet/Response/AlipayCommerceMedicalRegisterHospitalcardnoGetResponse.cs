using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalRegisterHospitalcardnoGetResponse.
    /// </summary>
    public class AlipayCommerceMedicalRegisterHospitalcardnoGetResponse : AopResponse
    {
        /// <summary>
        /// 医院就诊卡号
        /// </summary>
        [XmlElement("card_no")]
        public string CardNo { get; set; }

        /// <summary>
        /// "如何获取"跳转链接
        /// </summary>
        [XmlElement("how_to_get_url")]
        public string HowToGetUrl { get; set; }

        /// <summary>
        /// 主标题（如：北京协和医院患者 ID）
        /// </summary>
        [XmlElement("main_title")]
        public string MainTitle { get; set; }

        /// <summary>
        /// 医院就诊卡号查询返回属性
        /// </summary>
        [XmlElement("res_prop")]
        public string ResProp { get; set; }

        /// <summary>
        /// 是否展示卡号填写（true: 需要填写）
        /// </summary>
        [XmlElement("show_card_flag")]
        public bool ShowCardFlag { get; set; }

        /// <summary>
        /// 副标题（如：请填写真实就诊卡号，否则加号会不通过）
        /// </summary>
        [XmlElement("sub_title")]
        public string SubTitle { get; set; }
    }
}
