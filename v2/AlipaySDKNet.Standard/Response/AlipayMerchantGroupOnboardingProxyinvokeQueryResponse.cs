using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayMerchantGroupOnboardingProxyinvokeQueryResponse.
    /// </summary>
    public class AlipayMerchantGroupOnboardingProxyinvokeQueryResponse : AopResponse
    {
        /// <summary>
        /// 商家确认授权且令牌生成后有值，不等迈进完成
        /// </summary>
        [XmlElement("app_auth_token")]
        public string AppAuthToken { get; set; }

        /// <summary>
        /// 授权方（商家侧）应用appid，与app_auth_token同时出现
        /// </summary>
        [XmlElement("auth_app_id")]
        public string AuthAppId { get; set; }

        /// <summary>
        /// 商家扫码进入待办确认授权的二维码跳转链接，商家确认中阶段有值
        /// </summary>
        [XmlElement("confirm_qr_code")]
        public string ConfirmQrCode { get; set; }

        /// <summary>
        /// 商家确认二维码的图片地址，商家确认中阶段有值
        /// </summary>
        [XmlElement("confirm_qr_code_img_url")]
        public string ConfirmQrCodeImgUrl { get; set; }

        /// <summary>
        /// 商家在网页端确认授权的链接，商家确认中阶段有值
        /// </summary>
        [XmlElement("confirm_web_link")]
        public string ConfirmWebLink { get; set; }

        /// <summary>
        /// 仅status=FAILED时有。PARAM_CHECK_FAILED-线索或商家复核失败；LEADS_AUDIT_REJECTED-线索审核驳回；PROXY_INVOKE_FAILED-商家代调用校验失败；MERCHANT_REJECTED-商家拒绝或确认超时
        /// </summary>
        [XmlElement("fail_code")]
        public string FailCode { get; set; }

        /// <summary>
        /// 仅status=FAILED时有，可直接展示
        /// </summary>
        [XmlElement("fail_reason")]
        public string FailReason { get; set; }

        /// <summary>
        /// 申请状态最后变更时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [XmlElement("gmt_modified")]
        public string GmtModified { get; set; }

        /// <summary>
        /// 服务商主体PID
        /// </summary>
        [XmlElement("isv_pid")]
        public string IsvPid { get; set; }

        /// <summary>
        /// 神券分配给服务商的线索ID
        /// </summary>
        [XmlElement("leads_id")]
        public string LeadsId { get; set; }

        /// <summary>
        /// 待迈进商家的支付宝PID
        /// </summary>
        [XmlElement("merchant_pid")]
        public string MerchantPid { get; set; }

        /// <summary>
        /// 当前所处节点。PROXY_INVOKING-商家代调用发起中；MERCHANT_CONFIRMING-商家确认中；STORE_CLAIMING-门店认领中；LEADS_AUDITING-线索审核中；COMPLETED-迈进完成；FAILED-流程中断
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 服务商侧业务标识，发起时传入，原样回传
        /// </summary>
        [XmlElement("unique_biz_id")]
        public string UniqueBizId { get; set; }
    }
}
