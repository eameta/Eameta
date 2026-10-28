// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public class ResponseModel
    {
        private static readonly long serialVersionUID = 8445617032523881407L;

        private String repCode;
        private String repMsg;
        private Object repData;

        /// <summary>
        /// 
        /// </summary>
        public ResponseModel()
        {
            this.repCode = RepCodeEnum.SUCCESS.Code;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repCodeEnum"></param>
        public ResponseModel(RepCodeEnum repCodeEnum)
        {
            this.setRepCodeEnum(repCodeEnum);
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <returns></returns>
        public static ResponseModel success()
        {
            return ResponseModel.successMsg("成功");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResponseModel successMsg(String message)
        {
            ResponseModel responseModel = new ResponseModel();
            responseModel.setRepMsg(message);
            return responseModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ResponseModel successData(Object data)
        {
            ResponseModel responseModel = new ResponseModel();
            responseModel.setRepCode(RepCodeEnum.SUCCESS.Code);
            responseModel.setRepData(data);
            return responseModel;
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResponseModel errorMsg(RepCodeEnum message)
        {
            ResponseModel responseModel = new ResponseModel();
            responseModel.setRepCodeEnum(message);
            return responseModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResponseModel errorMsg(String message)
        {
            ResponseModel responseModel = new ResponseModel();
            responseModel.setRepCode(RepCodeEnum.ERROR.Code);
            responseModel.setRepMsg(message);
            return responseModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repCodeEnum"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResponseModel errorMsg(RepCodeEnum repCodeEnum, String message)
        {
            ResponseModel responseModel = new ResponseModel();
            responseModel.setRepCode(repCodeEnum.Code);
            responseModel.setRepMsg(message);
            return responseModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResponseModel exceptionMsg(String message)
        {
            ResponseModel responseModel = new ResponseModel();
            responseModel.setRepCode(RepCodeEnum.EXCEPTION.Code);
            responseModel.setRepMsg(RepCodeEnum.EXCEPTION.Desc + ": " + message);
            return responseModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "ResponseModel{" + "repCode='" + repCode + '\'' + ", repMsg='"
                    + repMsg + '\'' + ", repData=" + repData + '}';
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool isSuccess()
        {
            return repCode == RepCodeEnum.SUCCESS.Code;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public String getRepCode()
        {
            return repCode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repCode"></param>
        public void setRepCode(String repCode)
        {
            this.repCode = repCode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repCodeEnum"></param>
        public void setRepCodeEnum(RepCodeEnum repCodeEnum)
        {
            this.repCode = repCodeEnum.Code;
            this.repMsg = repCodeEnum.Desc;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public String getRepMsg()
        {
            return repMsg;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repMsg"></param>
        public void setRepMsg(String repMsg)
        {
            this.repMsg = repMsg;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Object getRepData()
        {
            return repData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repData"></param>
        public void setRepData(Object repData)
        {
            this.repData = repData;
        }
    }
}
