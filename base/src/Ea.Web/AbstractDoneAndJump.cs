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
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Json;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 请求某页面成功后尝试跳转的页面基类
    /// </summary>
    [DesignIgnoreAttribute]
    internal abstract class AbstractDoneAndJump: AbstractPageControl
    {
        const string JS = @"Ea.SosDoneAndJump = function(url, redirectUrl){
  function start(){
    Ea.Pages.showLoading();
    $.ajax(url)
      .done(function(){ setTimeout(jump, 200); });
  }

  function jump(){
    $.ajax(redirectUrl)
      .done(function(){
        Ea.Pages.get(redirectUrl);
      })
      .fail(function(){
        setTimeout(jump, 200);
      });
  }

  start();
};";

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            // 注册函数供返回调用
            Script.RegisterAfterJs(JS);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="redirectUrl"></param>
        protected void Register(string url, string redirectUrl)
        {
            HttpContext.WriteEndJson(new JsonObject()
                .AddValue("action", "Sos.DoneAndJump")
                .AddValue("url", url)
                .AddValue("redirectUrl", redirectUrl));
        }
    }
}
