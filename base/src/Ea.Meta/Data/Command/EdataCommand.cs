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
using Ea.Data.Island;

namespace Ea.Data.Command
{
    /// <summary>
    /// 
    /// </summary>
    public static class EdataCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="checkVersionFieldNames">需要强制版本检查的字段名集合（仅修改时生效）</param>
        /// <returns></returns>
        public static void Execute(IRunningContext runningContext, Edata data, IEnumerable<string> checkVersionFieldNames = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            switch (data.Status)
            {
                case DataStatus.New:
                    EdataAddCommand.Execute(runningContext, data);
                    break;

                case DataStatus.Existing:
                    EdataModifyCommand.Execute(runningContext, data, checkVersionFieldNames);
                    break;

                case DataStatus.Deleting:
                    EdataDeleteCommand.Execute(runningContext, data.DataKey);
                    break;

                default:
                    throw new NotSupportedException();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ICommand Wrap(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            switch (data.Status)
            {
                case DataStatus.New:
                    return EdataAddCommand.Wrap(runningContext, data);

                case DataStatus.Existing:
                    return EdataModifyCommand.Wrap(runningContext, data);

                case DataStatus.Deleting:
                    return EdataDeleteCommand.Wrap(runningContext, data.DataKey);

                default:
                    throw new NotSupportedException();
            }
        }

    }
}
