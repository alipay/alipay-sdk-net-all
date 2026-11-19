using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMerchantSolutionBatchSubmitModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMerchantSolutionBatchSubmitModel : AopObject
    {
        /// <summary>
        /// 商户以何种维度进行提报。只支持两种枚举值org和orgSource。如果为org，则本次提报商户归属主体为org机构；如果为orgSource，则本次提报商户归属主体为source服务商；如果不传入则默认为orgSource；传入其他值会触发参数错误
        /// </summary>
        [XmlElement("admit_mode")]
        public string AdmitMode { get; set; }

        /// <summary>
        /// 解决方案数据提报中，提报的文件信息
        /// </summary>
        [XmlArray("file_info")]
        [XmlArrayItem("alipay_solution_file")]
        public List<AlipaySolutionFile> FileInfo { get; set; }

        /// <summary>
        /// 商户类型,可选值：NORMAL（普通商家）/ MINI（小微商家）。不传时默认为NORMAL，走普通商家准入链路。
        /// </summary>
        [XmlElement("mrch_type")]
        public string MrchType { get; set; }

        /// <summary>
        /// 外部批次号，在外部系统中唯一标识一个提报批次
        /// </summary>
        [XmlElement("out_batch_no")]
        public string OutBatchNo { get; set; }

        /// <summary>
        /// 解决方案对应的场景code，部分解决方案不区分场景时，可传default
        /// </summary>
        [XmlElement("scene_code")]
        public string SceneCode { get; set; }

        /// <summary>
        /// 标识唯一的解决方案
        /// </summary>
        [XmlElement("solution_code")]
        public string SolutionCode { get; set; }
    }
}
