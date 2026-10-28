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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Filling.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("10007903-e751-4851-9add-4c28ecf4b978")] //0379001051e751489add4c28ecf4b978
    public sealed class BiciteBfieldToBiciteBfield : AbstractBfieldFilling<AbstractBiciteBfield, AbstractBiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, AbstractBiciteBfield sourceBfield, AbstractBiciteBfield targetBfield)
        {
            EntityBicite sourceBicite = sourceBfield.EntityBicite;
            EntityBicite targetBicite = targetBfield.EntityBicite;
            return sourceBicite.IsCompatible(targetBicite);
        }

        /// <summary>
        /// 数据转换装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="fillingItem"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="sourceName"></param>
        /// <param name="sourceData"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetName"></param>
        /// <param name="targetData"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, BfieldToBfieldFillingItem fillingItem, AbstractBiciteBfield sourceBfield, string sourceName, Edata sourceData, AbstractBiciteBfield targetBfield, string targetName, Edata targetData)
        {
            targetData.SetDataKey(targetBfield.EntityBicite, sourceData.GetDataKey(sourceBfield.EntityBicite));
        }
    }
}
