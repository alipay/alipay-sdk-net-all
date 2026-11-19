using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AnttechMorseMarketingIdcardRecognizeQueryResponse.
    /// </summary>
    public class AnttechMorseMarketingIdcardRecognizeQueryResponse : AopResponse
    {
        /// <summary>
        /// true 本次查询业务流水号（成功 / 失败均返回）
        /// </summary>
        [XmlElement("biz_no")]
        public string BizNo { get; set; }

        /// <summary>
        /// 质检结果，与质检接口落库结果同值
        /// </summary>
        [XmlElement("check_result")]
        public string CheckResult { get; set; }

        /// <summary>
        /// 证件裁剪状态（预留能力），本期固定返回 NOT_TRIGGERED
        /// </summary>
        [XmlElement("crop_status")]
        public string CropStatus { get; set; }

        /// <summary>
        /// OCR 识别结果密文，仅 ocr_status=SUCCESS 时返回
        /// </summary>
        [XmlElement("ocr_result")]
        public string OcrResult { get; set; }

        /// <summary>
        /// OCR 识别状态
        /// </summary>
        [XmlElement("ocr_status")]
        public string OcrStatus { get; set; }

        /// <summary>
        /// 质检是否放行：true=质检通过 / 降级放行
        /// </summary>
        [XmlElement("passed")]
        public bool Passed { get; set; }

        /// <summary>
        /// 回显质检请求 request_id
        /// </summary>
        [XmlElement("request_id")]
        public string RequestId { get; set; }

        /// <summary>
        /// 证件面：portrait=人像面 / emblem=国徽面
        /// </summary>
        [XmlElement("side")]
        public string Side { get; set; }
    }
}
