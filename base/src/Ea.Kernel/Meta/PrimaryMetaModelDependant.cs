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
using System.Globalization;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PrimaryMetaModelDependant : MetaModelDependant<IPrimaryMetaModel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="model"></param>
        public PrimaryMetaModelDependant(MetaModelDependentLevel level, IPrimaryMetaModel model)
        {
            Level = level;
            Model = model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="model"></param>
        /// <param name="dependant"></param>
        public PrimaryMetaModelDependant(MetaModelDependentLevel level, IPrimaryMetaModel model, IMetaModel dependant)
        {
            Level = level;
            Model = model;
            Dependant = dependant;
        }

        /// <summary>
        /// 依赖者
        /// <para>
        /// 实际持有依赖的模型：默认为主模型自身，也可能是主模型的下级模型（如字段、控件等）。
        /// </para>
        /// </summary>
        public IMetaModel Dependant
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        public void Merge(PrimaryMetaModelDependant source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            if (source.Model != Model)
            {
                throw new CodeException("Source's model is not equals current's model.");
            }
            if (Level < source.Level)
            {
                Level = source.Level;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, PrimaryMetaModelDependant d1, PrimaryMetaModelDependant d2)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (d1 == null)
            {
                return d2 == null ? 0 : -1;
            }

            if (d2 == null)
            {
                return 1;
            }

            string text1 = d1.Model.GetDesigningDisplayName(runningContext) ?? d1.Model.MetaPath;
            string text2 = d2.Model.GetDesigningDisplayName(runningContext) ?? d2.Model.MetaPath;
            return String.Compare(text1, text2, true, CultureInfo.CurrentCulture);
        }
    }
}
