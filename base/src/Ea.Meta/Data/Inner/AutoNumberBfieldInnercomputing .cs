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

using Ea.Data.AutoNumerical;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 自动编号交互计算
    /// </summary>
    public sealed class AutoNumberBfieldInnercomputing : AbstractInnercomputing
    {
        readonly AutoNumber autoNumber;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intercomputation"></param>
        public AutoNumberBfieldInnercomputing(AutoNumber autoNumber)
            : base(autoNumber.MetaPath, autoNumber.DependEntityFieldBits, autoNumber.Bfield.EntityFields)
        {
            this.autoNumber = autoNumber;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return autoNumber.Bfield.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            AutoNumberBfield bfield = autoNumber.Bfield;
            if (data.Status == DataStatus.Deleting || !string.IsNullOrEmpty(data.GetString(bfield.EntityField.Name)))
            {
                return;
            }

            data[bfield.EntityField.Name] = autoNumber.Evaluate(runningContext, data);
        }
    }
}
