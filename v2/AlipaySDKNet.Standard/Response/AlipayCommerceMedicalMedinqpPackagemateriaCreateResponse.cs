using System;
using System.Xml.Serialization;

namespace Aop.Api.Response
{
    /// <summary>
    /// AlipayCommerceMedicalMedinqpPackagemateriaCreateResponse.
    /// </summary>
    public class AlipayCommerceMedicalMedinqpPackagemateriaCreateResponse : AopResponse
    {
        /// <summary>
        /// 画眉渲染返回的海报图 URL背图
        /// </summary>
        [XmlElement("back_poster_url")]
        public string BackPosterUrl { get; set; }

        /// <summary>
        /// 物料内容信息
        /// </summary>
        [XmlElement("materia_content")]
        public string MateriaContent { get; set; }

        /// <summary>
        /// 画眉渲染返回的海报图 URL
        /// </summary>
        [XmlElement("poster_url")]
        public string PosterUrl { get; set; }

        /// <summary>
        /// 生成二维码后上传 AFTS 返回的公开访问 URL
        /// </summary>
        [XmlElement("qr_image_url")]
        public string QrImageUrl { get; set; }

        /// <summary>
        /// 二维码指向的服务包详情页 URL
        /// </summary>
        [XmlElement("redirect_url")]
        public string RedirectUrl { get; set; }
    }
}
