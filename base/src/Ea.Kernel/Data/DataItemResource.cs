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
using Ea.Expressive;
using Ea.Globalization;
using Ea.Properties;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResource
    {
        /// <summary>
        /// 
        /// </summary>
        public const char PREFIX_MULTI = 'm';
        /// <summary>
        /// 
        /// </summary>
        public const char PREFIX_SINGLE = 's';

        /// <summary>
        /// 空集合
        /// </summary>
        public static readonly IList<DataItemResource> EmptyDataItemResources = new List<DataItemResource>().AsReadOnly();

        // 数据的规格说明，作为数据的补充说明，一种类型的规格只能有一种
        private readonly Dictionary<Type, object> specs = new Dictionary<Type, object>();
        private CandidateMultilingualText displayName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="alias"></param>
        /// <param name="specs"></param>
        internal DataItemResource(bool isMulti, Comb ownerId, Type type, string itemKey, string alias, object[] specs = null)
        {
            Debug.Assert(type != null);

            IsMulti = isMulti;
            OwnerId = ownerId;
            Type = type;
            ItemKey = itemKey ?? String.Empty;
            IsVariableSource = typeof(IVariableSource).IsAssignableFrom(type);
            ContainerKey = BuildContainerKey(type, itemKey);
            GlobalName = BuildGlobalNameInternal(isMulti, ownerId, type, itemKey);
            Alias = alias;
            if (specs != null)
            {
                foreach (object spec in specs)
                {
                    this.specs.Add(spec.GetType(), spec);
                }
            }
        }

        /// <summary>
        /// 资源标识（即拥有本数据项的数据资源的标识）
        /// </summary>
        public Comb OwnerId
        {
            get;
        }

        /// <summary>
        /// 是否为多数据项
        /// </summary>
        public bool IsMulti
        {
            get;
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public Type Type
        {
            get;
        }

        /// <summary>
        /// 数据项标识
        /// </summary>
        public string ItemKey
        {
            get;
        }

        /// <summary>
        /// 在本层容器中的唯一标识（多数据项和单数据项的容器不同，所以标识可以相同）
        /// </summary>
        public string ContainerKey
        {
            get;
        }

        /// <summary>
        /// 全局唯一名称（可以用作表达式上下文中的参数或变量名）
        /// </summary>
        public string GlobalName
        {
            get;
        }

        /// <summary>
        /// 获取别名或全局唯一名称，建议优先采用没有被覆盖的别名（提示：这里并未判断别名是否被覆盖）
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public string GetAliasOrGlobalName(ExpressionResource expressionResource)
        {
            if (expressionResource == null)
            {
                return HasAlias ? Alias : GlobalName;
            }

            // 别名可能已被更高优先级的数据项占用（尤其是空别名默认数据源），被占用时回退为全名
            return expressionResource.GetAvailableAlias(this) ?? GlobalName;
        }

        /// <summary>
        /// 是否为表达式变量源（变量表）
        /// </summary>
        public bool IsVariableSource
        {
            get;
        }

        /// <summary>
        /// 别名，空引用表示无别名
        /// </summary>
        public string Alias
        {
            get;
        }

        /// <summary>
        /// 是否有别名
        /// </summary>
        public bool HasAlias
        {
            get => Alias != null;
        }

        /// <summary>
        /// 尝试获取指定类型的数据规格
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="spec"></param>
        /// <returns></returns>
        public bool TryGetSpec<T>(out T spec)
        {
            object specObject;
            if (!specs.TryGetValue(typeof(T), out specObject))
            {
                // 尝试查找派生类型
                foreach (KeyValuePair<Type, object> pair in specs)
                {
                    if (typeof(T).IsAssignableFrom(pair.Key))
                    {
                        specObject = pair.Value;
                    }
                }
            }

            if (specObject != null)
            {
                try
                {
                    spec = (T)specObject;
                    return true;
                }
                catch (InvalidCastException ex)
                {
                    throw new DataContextException($"Fail to cast \"{GlobalName}\"'s Spec to \"{typeof(T).Name}\".", ex);
                }
            }

            spec = default(T);
            return false;
        }

        /// <summary>
        /// 获取指定类型的数据规格
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T GetSpec<T>()
        {
            try
            {
                object specObject;
                if (specs.TryGetValue(typeof(T), out specObject))
                {
                    return (T)specObject;
                }

                // 尝试查找派生类型
                foreach (KeyValuePair<Type, object> pair in specs)
                {
                    if (typeof(T).IsAssignableFrom(pair.Key))
                    {
                        return (T)pair.Value;
                    }
                }

                throw new DataContextException($"Fail to find Spec \"{typeof(T).Name}\" in DataItemResource \"{GlobalName}\".");
            }
            catch (InvalidCastException ex)
            {
                throw new DataContextException($"Fail to cast \"{GlobalName}\"'s Spec to \"{typeof(T).Name}\".", ex);
            }
        }

        /// <summary>
        /// 是否存在指定类型的数据规格
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool ContainsSpec<T>()
        {
            if (specs.ContainsKey(typeof(T)))
            {
                return true;
            }

            // 尝试查找派生类型
            foreach (KeyValuePair<Type, object> pair in specs)
            {
                if (typeof(T).IsAssignableFrom(pair.Key))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="specType"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        public DataItemResource AddSpec(Type specType, object spec)
        {
            ArgumentValidation.CheckNull(nameof(specType), specType);
            ArgumentValidation.CheckNull(nameof(spec), spec);
            AddSpecImpl(specType, spec);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="specs"></param>
        /// <returns></returns>
        public DataItemResource AddSpecs(params object[] specs)
        {
            foreach (object spec in specs)
            {
                if (spec is object[])
                {
                    AddSpecsImpl((object[])spec);
                }
                else
                {
                    AddSpecImpl(spec);
                }
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_specs"></param>
        /// <returns></returns>
        public DataItemResource AddSpecs(params DataItemSpec[] _specs)
        {
            foreach (DataItemSpec spec in _specs)
            {
                AddSpecImpl(spec.Type, spec);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="specs"></param>
        private void AddSpecsImpl(object[] specs)
        {
            foreach (object spec in specs)
            {
                AddSpecImpl(spec);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spec"></param>
        private void AddSpecImpl(object spec)
        {
            if (spec is DataItemSpec dataItemSpec)
            {
                AddSpecImpl(dataItemSpec.Type, dataItemSpec.Spec);
            }
            else
            {
                AddSpecImpl(spec.GetType(), spec);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="specType"></param>
        /// <param name="spec"></param>
        private void AddSpecImpl(Type specType, object spec)
        {
            try
            {
                specs[specType] = spec;
                if (spec is IMetaModelIsogenies)
                {
                    ICollection<IMetaModel> isogenies = ((IMetaModelIsogenies)spec).GetIsogenies();
                    if (isogenies.Count > 0)
                    {
                        foreach(IMetaModel isogeny in isogenies)
                        {
                            specs[isogeny.GetType()] = isogeny;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DataContextException($"The spec ({specType}) has existed.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<object> GetSpecs()
        {
            return specs.Values;
        }

        /// <summary>
        /// 添加显示名称候选
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public DataItemResource AddDisplayName(MultilingualText text)
        {
            if (text != null)
            {
                DisplayName.AddCandidate(text);
            }
            return this;
        }

        /// <summary>
        /// 添加显示名称候选
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public DataItemResource AddDisplayName(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                DisplayName.AddCandidate(new HandlerMultilingualText((_) => text));
            }
            return this;
        }

        /// <summary>
        /// 添加显示名称候选
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public DataItemResource AddDisplayName(Func<IRunningContext, string> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            DisplayName.AddCandidate(new HandlerMultilingualText(handler));
            return this;
        }

        /// <summary>
        /// 显示名称
        /// </summary>
        public CandidateMultilingualText DisplayName
        {
            get { return displayName ??= new CandidateMultilingualText(); }
        }

        /// <summary>
        /// 同时加入到数据岛中
        /// </summary>
        public bool InIsland
        {
            get { return true; }
        }

        /// <summary>
        /// 生成数据项的容器标识
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        internal static string BuildContainerKey(Type type, string itemKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            return string.IsNullOrEmpty(itemKey)
                         ? TypeAbbreviation.GetAbbreviation(type)
                         : String.Concat(TypeAbbreviation.GetAbbreviation(type), "_", itemKey);
        }

        /// <summary>
        /// 生成数据项的全局名称（全局名称可以用于表达式上下文中的参数名）
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        internal static string BuildGlobalNameInternal(bool isMulti, Comb ownerId, Type type, string itemKey)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            return string.IsNullOrEmpty(itemKey)
                         ? String.Concat((isMulti ? PREFIX_MULTI : PREFIX_SINGLE), ownerId.ToString(), "_", TypeAbbreviation.GetAbbreviation(type))
                         : String.Concat((isMulti ? PREFIX_MULTI : PREFIX_SINGLE), ownerId.ToString(), "_", TypeAbbreviation.GetAbbreviation(type), "_", itemKey);
        }

        /// <summary>
        /// 生成数据项的全局名称（全局名称可以用于表达式上下文中的参数名）
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public static string BuildGlobalName<T>(bool isMulti, Comb ownerId, string itemKey)
        {
            return BuildGlobalNameInternal(isMulti, ownerId, typeof(T), itemKey);
        }

        /// <summary>
        /// 生成数据项的全局名称（全局名称可以用于表达式上下文中的参数名）
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public static string BuildGlobalName( bool isMulti, Comb ownerId,Type type, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return BuildGlobalNameInternal(isMulti, ownerId, type, itemKey);
        }

        /// <summary>
        /// 尝试分析全局名称
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="containerKey"></param>
        /// <returns></returns>
        public static bool TryParseGlobalName(string globalName, out bool isMulti, out Comb ownerId, out string containerKey)
        {
            ArgumentValidation.CheckEmpty(nameof(globalName), globalName);

            // 是否是多数据
            char first = globalName[0];
            switch(first)
            {
                case PREFIX_SINGLE:
                    isMulti = false;
                    break;

                case PREFIX_MULTI:
                    isMulti = true;
                    break;

                default:
                    return TryParseGlobalNameReturnFalse(out isMulti, out ownerId, out containerKey);
            }

            // 数据资源标识
            int underscoreIndex = globalName.IndexOf('_');
            if (underscoreIndex < 0)
            {
                return TryParseGlobalNameReturnFalse(out isMulti, out ownerId, out containerKey);
            }
            ownerId = Plain.DeserializeComb(globalName.Substring(1, underscoreIndex - 1));

            // 容器标识（包括：数据类型和数据项标识）
            int containerKeyStart = underscoreIndex + 1;
            if(containerKeyStart >= globalName.Length)
            {
                return TryParseGlobalNameReturnFalse(out isMulti, out ownerId, out containerKey);
            }
            containerKey = globalName.Substring(containerKeyStart);

            return true;
        }

        /// <summary>
        /// 尝试分析全局名称
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemType"></param>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public static bool TryParseGlobalName(string globalName, out bool isMulti, out Comb ownerId, out string itemType, out string itemName)
        {
            ArgumentValidation.CheckEmpty(nameof(globalName), globalName);

            // 是否是多数据
            char first = globalName[0];
            switch (first)
            {
                case PREFIX_SINGLE:
                    isMulti = false;
                    break;

                case PREFIX_MULTI:
                    isMulti = true;
                    break;

                default:
                    return TryParseGlobalNameReturnFalse(out isMulti, out ownerId, out itemType, out itemName);
            }

            // 数据资源标识
            int underscoreIndex = globalName.IndexOf('_');
            if (underscoreIndex < 0)
            {
                return TryParseGlobalNameReturnFalse(out isMulti, out ownerId, out itemType, out itemName);
            }
            ownerId = Plain.DeserializeComb(globalName.Substring(1, underscoreIndex - 1));

            // 容器标识（包括：数据类型和数据项标识）
            int containerKeyStart = underscoreIndex + 1;
            if (containerKeyStart >= globalName.Length)
            {
                return TryParseGlobalNameReturnFalse(out isMulti, out ownerId, out itemType, out itemName);
            }
            string containerKey = globalName.Substring(containerKeyStart);
            if (containerKey.Contains('_'))
            {
                itemType = containerKey.Substring(0, containerKey.IndexOf('_'));
                itemName = containerKey.Substring(itemType.Length + 1);
            }
            else
            {
                itemType = containerKey;
                itemName = string.Empty;
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="containerKey"></param>
        private static bool TryParseGlobalNameReturnFalse(out bool isMulti, out Comb ownerId, out string containerKey)
        {
            isMulti = false;
            ownerId = default(Comb);
            containerKey = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemType"></param>
        /// <param name="itemName"></param>
        private static bool TryParseGlobalNameReturnFalse(out bool isMulti, out Comb ownerId, out string itemType, out string itemName)
        {
            isMulti = false;
            ownerId = default(Comb);
            itemType = null;
            itemName = null;
            return false;
        }

        /// <summary>
        /// 是否是全局名称（否则应该是别名）
        /// </summary>
        /// <param name="globalName"></param>
        /// <returns></returns>
        internal static bool IsGlobalNameInternal(string globalName)
        {
            if (globalName.Length <= 2)
            {
                return false;
            }

            char first = globalName[0];
            switch (first)
            {
                case PREFIX_SINGLE:
                case PREFIX_MULTI:
                    break;

                default:
                    // 首字符不符合
                    return false;
            }

            char second = globalName[1];
            return second == '_';
        }

        /// <summary>
        /// 检查标识格式，只支持数字、字母和下划线
        /// </summary>
        /// <param name="key"></param>
        internal static void CheckKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            foreach(char chr in key)
            {
                if (char.IsLetterOrDigit(chr) || chr == '_')
                {
                    continue;
                }
                throw new DataContextException(Formatter.String(Resources.Ex_Ea_Data_DataItemResource_KeyInvalidFormat, key));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string EscapeKey(string key)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            StringBuilder builder = new StringBuilder(key.Length);
            foreach(char chr in key)
            {
                if (char.IsLetterOrDigit(chr))
                {
                    builder.Append(chr);
                }
                else
                {
                    builder.Append('_');
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        internal void Inspect(IRunningContext runningContext, IndentStringWriter writer)
        {
            string more = String.Empty;
            if (runningContext != null && specs.Count > 0)
            {
                List<string> specInspects = new List<string>(specs.Count);
                foreach(object spec in specs.Values)
                {
                    IDataItemSpecInspect inspect = spec as IDataItemSpecInspect;
                    if (inspect != null)
                    {
                        specInspects.Add(inspect.Inspect(runningContext, this));
                    }
                }
                if (specInspects.Count > 0)
                {
                    more = CUtil.Join(specInspects, Formatter.COMMA_SPACE);
                }
            }
            if (HasAlias)
            {
                more += " (别名:" + Alias + ")";
            }

            if (string.IsNullOrEmpty(ItemKey))
            {
                if (IsVariableSource)
                {
                    writer.WriteLine("{0} ({1}) [{2}] {3} {4}", IsMulti ? "=" : "-", "VariableSource", Type.Name, GlobalName, more);
                }
                else
                {
                    writer.WriteLine("{0} [{1}] {2} {3}", IsMulti ? "=" : "-", Type.Name, GlobalName, more);
                }
            }
            else
            {
                if (IsVariableSource)
                {
                    writer.WriteLine($"{(IsMulti ? "=" : " - ")} {ItemKey} (VariableSource) [{Type.Name}] {GlobalName} {more}");
                }
                else
                {
                    writer.WriteLine("{0} {1} [{2}] {3} {4}", IsMulti ? "=" : "-", ItemKey, Type.Name, GlobalName, more);
                }
            }
        }

        #region 创建单个项的枚举器，用于快速生成表达式资源

        /// <summary>
        /// 创建单个项的枚举器，用于快速生成表达式上下文
        /// </summary>
        /// <returns></returns>
        public IEnumerator<DataItemResource> CreateEnumerator()
        {
            return new SingleEnumerator(this);
        }

        /// <summary>
        /// 单个项的枚举器，用于快速生成表达式上下文
        /// </summary>
        private sealed class SingleEnumerator: IEnumerator<DataItemResource>
        {
            private readonly DataItemResource data;
            private int index = -1;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="data"></param>
            public SingleEnumerator(DataItemResource data)
            {
                this.data = data;
            }

            /// <summary>
            /// 
            /// </summary>
            DataItemResource IEnumerator<DataItemResource>.Current
            {
                get { return index == 0 ? data : null; }
            }

            /// <summary>
            /// 
            /// </summary>
            object System.Collections.IEnumerator.Current
            {
                get { return index == 0 ? data : null; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            bool System.Collections.IEnumerator.MoveNext()
            {
                return ++index == 0;
            }

            /// <summary>
            /// 
            /// </summary>
            void System.Collections.IEnumerator.Reset()
            {
                index = -1;
            }

            /// <summary>
            /// 
            /// </summary>
            void IDisposable.Dispose()
            {
            }
        }

        #endregion

        #region 对比全局名称或别名，并返回结果

        /// <summary>
        /// 对比全局名称或别名，并返回结果
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        public bool IsEquals(string globalName, out DataItemResource dataItemResource)
        {
            if (globalName == GlobalName || (HasAlias && Alias == globalName))
            {
                dataItemResource = this;
                return true;
            }

            dataItemResource = null;
            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public static DataItemResource Create<T>(bool isMulti, Comb ownerId, string itemKey)
        {
            return new DataItemResource(isMulti, ownerId, typeof(T), itemKey, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemKey"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public static DataItemResource Create<T>(bool isMulti, Comb ownerId, string itemKey, string alias)
        {
            return new DataItemResource(isMulti, ownerId, typeof(T), itemKey, alias);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public static DataItemResource Create(Type type, bool isMulti, Comb ownerId, string itemKey)
        {
            return new DataItemResource(isMulti, ownerId, type, itemKey, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="isMulti"></param>
        /// <param name="ownerId"></param>
        /// <param name="itemKey"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public static DataItemResource Create(Type type, bool isMulti, Comb ownerId, string itemKey, string alias)
        {
            return new DataItemResource(isMulti, ownerId, type, itemKey, alias);
        }
    }
}