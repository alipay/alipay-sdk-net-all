using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AlipayMsaasMediarecogAiguideItemsyncSyncModel Data Structure.
    /// </summary>
    [Serializable]
    public class AlipayMsaasMediarecogAiguideItemsyncSyncModel : AopObject
    {
        /// <summary>
        /// 商品档案文件下载URL，需至少7天有效
        /// </summary>
        [XmlElement("file_url")]
        public string FileUrl { get; set; }

        /// <summary>
        /// 服务商名称
        /// </summary>
        [XmlElement("isv_name")]
        public string IsvName { get; set; }

        /// <summary>
        /// 服务商PID，接入前向支付宝申请分配
        /// </summary>
        [XmlElement("isv_pid")]
        public string IsvPid { get; set; }

        /// <summary>
        /// 商户ID，为空时取isv_pid
        /// </summary>
        [XmlElement("merchant_id")]
        public string MerchantId { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        [XmlElement("merchant_name")]
        public string MerchantName { get; set; }

        /// <summary>
        /// 设备ID，支付宝IoT设备的唯一标识，由设备注册支付宝IoT平台时分配；无sn时传，同时传sn时需与sn解析结果一致。
        /// </summary>
        [XmlElement("n_device_id")]
        public string NDeviceId { get; set; }

        /// <summary>
        /// POS机ID，中石化门店收银终端的唯一标识，由中石化门店管理系统分配。用于推荐算法定位终端，可不传（不影响商品档案同步）。
        /// </summary>
        [XmlElement("pos_id")]
        public string PosId { get; set; }

        /// <summary>
        /// POS机名称
        /// </summary>
        [XmlElement("pos_name")]
        public string PosName { get; set; }

        /// <summary>
        /// 门店ID，中石化门店的唯一标识，由中石化门店管理系统分配，接入前需向支付宝侧报备。
        /// </summary>
        [XmlElement("shop_id")]
        public string ShopId { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        [XmlElement("shop_name")]
        public string ShopName { get; set; }

        /// <summary>
        /// 设备序列号（优先传）；sn 与 n_device_id 至少传一个。
        /// </summary>
        [XmlElement("sn")]
        public string Sn { get; set; }
    }
}
