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
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据存储器准备步骤
    /// </summary>
    sealed class MetaStoragePreparation : IMetaStoragePreparation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            try
            {
                DataConfigurationSection configurationSection = DataConfigurationSection.GetCurrent();
                BasicMetaAccessObject.SynchronizeSchema(runningContext, configurationSection);
                SpecialMetaAccessObject.SynchronizeSchema(runningContext, configurationSection);
                ImplementMetaAccessObject.SynchronizeSchema(runningContext, configurationSection);
            }
            catch(Exception ex)
            {
                if (ex is KernelErrorException)
                {
                    throw;
                }
                else
                {
                    throw new KernelErrorException($"准备元数据存储器时发生异常：{ex.Message}。", KernelErrorType.DbConnFail, ex);
                }
            }
        }
    }
}
