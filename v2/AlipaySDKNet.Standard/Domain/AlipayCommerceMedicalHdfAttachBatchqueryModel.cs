using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayCommerceMedicalHdfAttachBatchqueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayCommerceMedicalHdfAttachBatchqueryModel : AopObject
    {
        /// <summary>
        /// null
        /// </summary>
        [XmlArray("attachment_id_list")]
        [XmlArrayItem("string")]
        public List<string> AttachmentIdList { get; set; }

        /// <summary>
        /// 鉴权参数
        /// </summary>
        [XmlElement("auth_params")]
        public string AuthParams { get; set; }

        /// <summary>
        /// 鉴权方式（authtu转调时透传，由hdffile侧完成鉴权）
        /// </summary>
        [XmlElement("auth_way")]
        public string AuthWay { get; set; }

        /// <summary>
        /// 业务key（用于计算图片参数）
        /// </summary>
        [XmlElement("biz")]
        public string Biz { get; set; }

        /// <summary>
        /// 业务桶类型
        /// </summary>
        [XmlElement("biz_type")]
        public string BizType { get; set; }

        /// <summary>
        /// 超时时间ms
        /// </summary>
        [XmlElement("expire_time")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        [XmlElement("file_path")]
        public string FilePath { get; set; }

        /// <summary>
        /// 高度px
        /// </summary>
        [XmlElement("height")]
        public string Height { get; set; }

        /// <summary>
        /// 图片格式：jpg、jpeg、png、gif、bmp、webp、tiff、svg、ico、avif、heic等
        /// </summary>
        [XmlElement("img_format")]
        public string ImgFormat { get; set; }

        /// <summary>
        /// 调用方用户ID（鉴权用）
        /// </summary>
        [XmlElement("owner_id")]
        public string OwnerId { get; set; }

        /// <summary>
        /// null
        /// </summary>
        [XmlArray("patient_attachment_id_list")]
        [XmlArrayItem("string")]
        public List<string> PatientAttachmentIdList { get; set; }

        /// <summary>
        /// 附件参数
        /// </summary>
        [XmlElement("pic_params")]
        public string PicParams { get; set; }

        /// <summary>
        /// 尺寸类型
        /// </summary>
        [XmlElement("size_type")]
        public string SizeType { get; set; }

        /// <summary>
        /// 宽度px
        /// </summary>
        [XmlElement("width")]
        public string Width { get; set; }
    }
}
