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

namespace Ea.Data.Importable.Source
{
    /// <summary>
    /// 导入数据的持久化数据层
    /// </summary>
    public sealed class ImportPlanSourcePersistence : SqlitePersistence
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="importPlan"></param>
        /// <param name="filePath"></param>
        /// <param name="initialized"></param>
        public ImportPlanSourcePersistence(IRunningContext runningContext, ImportPlan importPlan, string filePath, bool initialized)
           : base(runningContext, new Entity[] { importPlan.Source.CreateDataEntity() }, false, true, filePath)
        {
            ImportPlan = importPlan;
        }

        /// <summary>
        /// 
        /// </summary>
        public ImportPlan ImportPlan
        {
            get;
        }
    }
}