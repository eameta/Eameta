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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件异常封装
    /// </summary>
    public sealed class ControlExceptionWrapper
    {
        private readonly Control control;
        private readonly Exception exception;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <param name="exception"></param>
        internal ControlExceptionWrapper(Control control, Exception exception)
        {
            this.control = control;
            this.exception = exception;
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Control
        {
            get { return control; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Exception Exception
        {
            get { return exception; }
        }
    }
}
