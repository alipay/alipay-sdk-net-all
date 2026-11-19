using System;
using System.Xml.Serialization;

namespace Aop.Api.Domain
{
    /// <summary>
    /// AnttechOceanbaseObglobalCustomerintertradeQueryModel Data Structure.
    /// </summary>
    [Serializable]
    public class AnttechOceanbaseObglobalCustomerintertradeQueryModel : AopObject
    {
        /// <summary>
        /// 官网passportId；支持原始账号或与region一致的DO/OS前缀。服务端去除首尾空白和前缀后，账号须为1至62位字母、数字、下划线或连字符。
        /// </summary>
        [XmlElement("passport_id")]
        public string PassportId { get; set; }

        /// <summary>
        /// 客户所属站点：DOMESTIC为国内，OVERSEAS为海外。仅查询对应站点的精确账号绑定；传入DO/OS前缀时须与站点一致。
        /// </summary>
        [XmlElement("region")]
        public string Region { get; set; }
    }
}
