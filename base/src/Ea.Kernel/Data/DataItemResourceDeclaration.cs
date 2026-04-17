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

using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;
using SixLabors.ImageSharp.Processing.Processors.Convolution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("76517a03-2ab5-485f-9416-7a80f02a7c70")] //037a5176b52a5f4894167a80f02a7c70
    public sealed class DataItemResourceDeclaration: SecondaryMetaModel
    {
        private Type type;
        private string itemKey;

        private string containerKey;

        /// <summary>
        /// 
        /// </summary>
        public bool IsMulti
        {
            get;
            set;
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public Type Type
        {
            get { return type ?? typeof(object); }
            set
            {
                type = value;
                containerKey = null;
            }
        }

        /// <summary>
        /// 数据项标识
        /// </summary>
        public string ItemKey
        {
            get { return itemKey; }
            set
            {
                itemKey = value;
                containerKey = null;
            }
        }

        /// <summary>
        /// 支持别名
        /// </summary>
        public bool EnableAlias
        {
            get;
            set;
        }

        /// <summary>
        /// 别名
        /// </summary>
        [XmlIgnoreValue("")]
        public string Alias
        {
            get;
            set;
        } = string.Empty;

        /// <summary>
        /// 规格模型标识
        /// </summary>
        public MetaModelKey SpecKey
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为固定项（即程序生成加入，且不可修改和删除）
        /// </summary>
        [XmlIgnore]
        public bool IsFixed
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是变量
        /// </summary>
        [XmlIgnore]
        public bool IsVariable
        {
            get => Type.IsAssignableTo(typeof(IVariableSource)) && SpecKey != null;
        }

        /// <summary>
        /// 在本层容器中的唯一标识（多数据项和单数据项的容器不同，所以标识可以相同）
        /// </summary>
        public string ContainerKey
        {
            get
            {
                return containerKey ??= DataItemResource.BuildContainerKey(Type, ItemKey);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            if (SpecKey == null)
            {
                return String.Empty;
            }

            IMetaModel model = MetaUtil.EnsureGet(runningContext, SpecKey);
            return model.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(IsMulti ? nameof(DataResourceDeclaration.MultiItems): nameof(DataResourceDeclaration.Items), ContainerKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="ownerId"></param>
        /// <returns></returns>
        internal DataItemResource CreateDataItemResource(IRunningContext runningContext, Comb ownerId)
        {
            DataItemResource dir = DataItemResource.Create(Type, IsMulti, ownerId, ItemKey, EnableAlias ? Alias : null);
            if (ModelComment != null)
            {
                dir.AddDisplayName(new PlainMultilingualText(ModelComment));
            }
            if (SpecKey != null)
            {
                IMetaModel model = MetaUtil.EnsureGet(runningContext, SpecKey);
                dir.AddSpec(model.GetType(), model);
            }
            return dir;
        }
    }
}
