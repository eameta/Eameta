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
using System.IO;
using System.Text;
using Ea.Security;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractResourceReader: IResourceReader
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        byte[] IResourceReader.ReadBytes(IRunningContext runningContext, WebResource webResource)
        {
            return ReadBytes(runningContext, webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected abstract byte[] ReadBytes(IRunningContext runningContext, WebResource webResource);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        string IResourceReader.GetStamp(IRunningContext runningContext, WebResource webResource)
        {
            return GetStamp(runningContext, webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        protected virtual string GetStamp(IRunningContext runningContext, WebResource webResource)
        {
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, ReadBytes(runningContext, webResource));
        }
    }
}
