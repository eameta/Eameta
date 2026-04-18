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
    public sealed class RepCodeEnum
    {
        /** 0001 - 0099 网关应答码 */
        public static RepCodeEnum SUCCESS = new RepCodeEnum("0000", "成功");
        public static RepCodeEnum ERROR = new RepCodeEnum("0001", "操作失败");
        public static RepCodeEnum EXCEPTION = new RepCodeEnum("9999", "服务器内部异常");

        public static RepCodeEnum BLANK_ERROR = new RepCodeEnum("0011", "{0}不能为空");
        public static RepCodeEnum NULL_ERROR = new RepCodeEnum("0011", "{0}不能为空");
        public static RepCodeEnum NOT_NULL_ERROR = new RepCodeEnum("0012", "{0}必须为空");
        public static RepCodeEnum NOT_EXIST_ERROR = new RepCodeEnum("0013", "{0}数据库中不存在");
        public static RepCodeEnum EXIST_ERROR = new RepCodeEnum("0014", "{0}数据库中已存在");
        public static RepCodeEnum PARAM_TYPE_ERROR = new RepCodeEnum("0015", "{0}类型错误");
        public static RepCodeEnum PARAM_FORMAT_ERROR = new RepCodeEnum("0016", "{0}格式错误");

        public static RepCodeEnum API_CAPTCHA_INVALID = new RepCodeEnum("6110", "验证码已失效，请重新获取");
        public static RepCodeEnum API_CAPTCHA_COORDINATE_ERROR = new RepCodeEnum("6111", "验证失败");
        public static RepCodeEnum API_CAPTCHA_ERROR = new RepCodeEnum("6112", "获取验证码失败,请联系管理员");
        public static RepCodeEnum API_CAPTCHA_BASEMAP_NULL = new RepCodeEnum("6113", "底图未初始化成功，请检查路径");


        public static RepCodeEnum API_REQ_LIMIT_GET_ERROR = new RepCodeEnum("6201", "get接口请求次数超限，请稍后再试!");
        public static RepCodeEnum API_REQ_INVALID = new RepCodeEnum("6206", "无效请求，请重新获取验证码");

        public static RepCodeEnum API_REQ_LOCK_GET_ERROR = new RepCodeEnum("6202", "接口验证失败数过多，请稍后再试");

        public static RepCodeEnum API_REQ_LIMIT_CHECK_ERROR = new RepCodeEnum("6204", "check接口请求次数超限，请稍后再试!");

        public static RepCodeEnum API_REQ_LIMIT_VERIFY_ERROR = new RepCodeEnum("6205", "verify请求次数超限!");

        private String code;
        private String desc;

        RepCodeEnum(String code, String desc)
        {
            this.code = code;
            this.desc = desc;
        }

        /// <summary>
        /// 
        /// </summary>
        public String Code
        {
            get { return code; }
        }

        /// <summary>
        /// 
        /// </summary>
        public String Desc
        {
            get { return desc; }
        }

        /** 将入参fieldNames与this.desc组合成错误信息
         *  {fieldName}不能为空
         * @param fieldNames
         * @return
         */
        public ResponseModel parseError(params Object[] fieldNames)
        {
            ResponseModel errorMessage = new ResponseModel();
            String newDesc = String.Format(desc, fieldNames);

            errorMessage.setRepCode(this.code);
            errorMessage.setRepMsg(newDesc);
            return errorMessage;
        }
    }
}
