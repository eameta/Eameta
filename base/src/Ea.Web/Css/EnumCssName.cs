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
using System.IO;
using Ea.Data;
using Ea.Web.Resource;

namespace Ea.Web.Css
{
    /// <summary>
    /// 内嵌（枚举）样式名称（有些可以支持元数据重定义）
    /// </summary>
    public sealed class EnumCssName
    {
        private const string NAME_PREFIX = "eae-";

        private readonly Type groupType;
        private readonly object value;
        private readonly string name;

        // 元数据重定义
        private readonly Comb id;
        private readonly string resourceKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupType"></param>
        /// <param name="value"></param>
        private EnumCssName(Type groupType, object value)
        {
            this.groupType = groupType;
            this.value = value;
        }

        /// <summary>
        /// 内嵌（枚举）样式名称（支持元数据重定义）
        /// </summary>
        /// <param name="groupType"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="index"></param>
        public EnumCssName(Type groupType, Comb id, object value, uint index): this(groupType, id, value, index, null)
        {
        }

        /// <summary>
        /// 内嵌（枚举）样式名称（支持元数据重定义）
        /// </summary>
        /// <param name="groupType"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="index"></param>
        /// <param name="fixedName"></param>
        public EnumCssName(Type groupType, Comb id, object value, uint index, string fixedName) : this(groupType, value)
        {
            this.id = id;

            if (string.IsNullOrEmpty(fixedName))
            {
                name = string.Concat(NAME_PREFIX, ZBase32Encoder.FromUInt(index));
                IsFixedName = false;
            }
            else
            {
                name = fixedName;
                IsFixedName = true;
            }
            resourceKey = WebResource.InternalBuildKey(groupType.Assembly, string.Concat(groupType.FullName, ".", value, ".css"));
        }

        /// <summary>
        /// 内嵌（枚举）样式名称（不支持元数据重定义）
        /// </summary>
        /// <param name="groupType"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public EnumCssName(Type groupType, string name, object value)
            : this(groupType, value)
        {
            this.name = name;
            IsFixedName = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type GroupType
        {
            get { return groupType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ValueOrName
        {
            get { return value != null ? value.ToString() : name; }
        }

        /// <summary>
        /// 是否是固定名字
        /// </summary>
        public bool IsFixedName
        {
            get;
            private set;
        }

        #region 与元数据重定义相关属性

        /// <summary>
        /// 标识（为空值表示不支持元数据重定义）
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceKey
        {
            get { return resourceKey; }
        }

        #endregion

        /// <summary>
        /// 读取样式表内容（可能返回空引用）
        /// </summary>
        /// <param name="replaceToken"></param>
        /// <returns></returns>
        public string ReadResource(bool replaceToken)
        {
            if (id == Comb.Empty)
            {
                return null;
            }

            string resourceName = string.Concat(groupType.FullName, ".", value, ".css");
            string content;

            using (Stream stream = groupType.Assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    return null;
                }
                content = new StreamReader(stream).ReadToEnd();
            }

            return replaceToken ? ReplaceToken(content) : content;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="replaceToken"></param>
        /// <returns></returns>
        public string Read(IRunningContext runningContext, bool replaceToken)
        {
            if (id == Comb.Empty)
            {
                return null;
            }

            EnumCssItem metaModel;
            if (runningContext.Service<IEnumCssItemService>().TryGet(id, out metaModel))
            {
                string content = metaModel.Content;
                return replaceToken ? ReplaceToken(content) : content;
            }
            return ReadResource(replaceToken);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        private string ReplaceToken(string content)
        {
            return content.Replace("$", name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static EnumCssNameHelper GetHelper(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<EnumCssNameHelper>(delegate { return new EnumCssNameHelper(kernel); });
        }
    }
}
