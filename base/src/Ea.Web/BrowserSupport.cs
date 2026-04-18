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

namespace Ea.Web
{
    /// <summary>
    /// 浏览器特征
    /// </summary>
    public sealed class BrowserSupport
    {
        /// <summary>
        /// 浏览器特征
        /// </summary>
        /// <param name="request"></param>
        internal BrowserSupport(HttpRequest request)
        {
            string agent = request.UserAgent ?? String.Empty;

            IsFirefox = (agent.Contains("Firebird", StringComparison.InvariantCultureIgnoreCase) || agent.Contains("Firefox", StringComparison.InvariantCultureIgnoreCase));
            IsChrome = agent.Contains("Chrome", StringComparison.InvariantCultureIgnoreCase);
            IsSafari = agent.Contains("Safari", StringComparison.InvariantCultureIgnoreCase);
            IsOpera = agent.Contains("Opera", StringComparison.InvariantCultureIgnoreCase);

            if (IsFirefox)
            {
                DownloadFileNameEscapable = false;
            }
            else
            {
                DownloadFileNameEscapable = true;
            }

            if (IsOpera)
            {
                XMsdownload = false;
            }
            else
            {
                XMsdownload = true;
            }


            if (IsSafari && !IsChrome)
            {
                FileNameNeedEncodingPrefix = true;
            }
            else
            {
                FileNameNeedEncodingPrefix = false;
            }

            IsMobile = agent.Contains("Mobile", StringComparison.InvariantCultureIgnoreCase) || agent.Contains("Mobi", StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsFirefox
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsChrome
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsSafari
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsOpera
        {
            get;
        }

        /// <summary>
        /// 是否支持下载文件名转义（避免中文乱码，但Firefox下不能转义，否则乱码）
        /// </summary>
        public bool DownloadFileNameEscapable
        {
            get;
        }

        /// <summary>
        /// 是否支持application/x-msdownload，Opera浏览器不认识application/x-msdownload，会错误处理为exe程序
        /// </summary>
        public bool XMsdownload
        {
            get;
        }

        /// <summary>
        /// 解决Safari浏览器下载有中文文件名的附件时乱码的问题
        /// </summary>
        public bool FileNameNeedEncodingPrefix
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsMobile
        {
            get;
        }
    }
}
