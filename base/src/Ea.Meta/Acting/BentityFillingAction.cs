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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [UsualMetaModel]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("b6d57403-94d8-419d-b1e9-46ac5e7c133a")] //0374d5b6d8949d41b1e946ac5e7c133a
    public sealed class BentityFillingAction : Action
    {
        private BentityFillingActionFilling filling;

        /// <summary>
        /// 
        /// </summary>
        public string TargetSourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityFillingActionFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBentity
        {
            get;
            private set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);

            TargetBentity = ExpressionResource.GetBySourcePrefix(TargetSourcePrefix).GetSpec<Bentity>();
            Filling.EnsureInitialized(runningContext);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return Formatter.String(runningContext.Kernel, UsualTextTemplate.Items, Filling.Items.Count);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (!Filling.IsEmpty)
            {
                Filling.Fill(runningContext, expressionContext);
            }
        }
    }
}