using FileItem = Aop.Api.Util.FileItem;
using System;
using System.Collections.Generic;
using Aop.Api.Response;
using Aop.Api.Util;

namespace Aop.Api.Request
{
    /// <summary>
    /// AOP API: datadigital.fincloud.generalsaas.ocr.llm.detect
    /// </summary>
    public class DatadigitalFincloudGeneralsaasOcrLlmDetectRequest : IAopUploadRequest<DatadigitalFincloudGeneralsaasOcrLlmDetectResponse>
    {
        /// <summary>
        /// 指定需要提取的字段名称，类型为字符串数组，字段名可自定义，与 ocr_type 互不约束。传入非空数组时按指定字段结构化抽取；不传或传空数组时，按材料类型默认字段或通用模式抽取。
        /// </summary>
        public List<string> ExtractFields { get; set; }

        /// <summary>
        /// 二进制流图片，大小限制1M
        /// </summary>
        public FileItem FileContent { get; set; }

        /// <summary>
        /// 待识别图片的材料类型。传入枚举编码时按对应材料默认字段抽取；不传或传 OTHER 时使用通用识别模式。可通过 extract_fields 指定需要提取的字段。
        /// </summary>
        public string OcrType { get; set; }

        /// <summary>
        /// 客户业务单据号，请保证幂等性。
        /// </summary>
        public string OuterOrderNo { get; set; }

        /// <summary>
        /// 大模型识别提示词
        /// </summary>
        public string Prompt { get; set; }

        #region IAopRequest Members
		private bool needEncrypt=false;
		private string apiVersion = "1.0";
		private string terminalType;
		private string terminalInfo;
        private string prodCode;
		private string notifyUrl;
        private string returnUrl;
		private AopObject bizModel;
        private Dictionary<string, string> udfParams; //add user-defined text parameters

    	 public void SetNeedEncrypt(bool needEncrypt){
             this.needEncrypt=needEncrypt;
        }

        public bool GetNeedEncrypt(){

            return this.needEncrypt;
        }

		public void SetNotifyUrl(string notifyUrl){
            this.notifyUrl = notifyUrl;
        }

        public string GetNotifyUrl(){
            return this.notifyUrl;
        }

        public void SetReturnUrl(string returnUrl){
            this.returnUrl = returnUrl;
        }

        public string GetReturnUrl(){
            return this.returnUrl;
        }

		public void SetTerminalType(String terminalType){
			this.terminalType=terminalType;
		}

    	public string GetTerminalType(){
    		return this.terminalType;
    	}

    	public void SetTerminalInfo(String terminalInfo){
    		this.terminalInfo=terminalInfo;
    	}

    	public string GetTerminalInfo(){
    		return this.terminalInfo;
    	}

        public void SetProdCode(String prodCode){
            this.prodCode=prodCode;
        }

        public string GetProdCode(){
            return this.prodCode;
        }

		public void SetApiVersion(string apiVersion){
            this.apiVersion=apiVersion;
        }

        public string GetApiVersion(){
            return this.apiVersion;
        }

        public string GetApiName()
        {
            return "datadigital.fincloud.generalsaas.ocr.llm.detect";
        }

        public void PutOtherTextParam(string key, string value) 
        {
            if(this.udfParams == null) 
            {
                this.udfParams = new Dictionary<string, string>();
            }
            this.udfParams.Add(key, value);
        }

        public IDictionary<string, string> GetParameters()
        {
            AopDictionary parameters = new AopDictionary();
            parameters.Add("extract_fields", this.ExtractFields);
            parameters.Add("ocr_type", this.OcrType);
            parameters.Add("outer_order_no", this.OuterOrderNo);
            parameters.Add("prompt", this.Prompt);
            if(udfParams != null) 
            {
                parameters.AddAll(this.udfParams);
            }
            return parameters;
        }
		
		public AopObject GetBizModel()
        {
            return this.bizModel;
        }

        public void SetBizModel(AopObject bizModel)
        {
            this.bizModel = bizModel;
        }

        #endregion

        #region IAopUploadRequest Members

        public IDictionary<string, FileItem> GetFileParameters()
        {
            IDictionary<string, FileItem> parameters = new Dictionary<string, FileItem>();
            parameters.Add("file_content", this.FileContent);
            return parameters;
        }

        #endregion
    }
}
