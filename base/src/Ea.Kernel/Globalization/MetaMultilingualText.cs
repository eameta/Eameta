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
using System.Reflection;
using System.Threading;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 元模型的多语言文本
    /// </summary>
    public sealed class MetaMultilingualText : MultilingualText
    {
        /// <summary>
        /// 
        /// </summary>
        public const string DISPLAY_NAME = "DisplayName";

        private readonly IMetaModel host;
        private readonly string property;
        private string name;

        private readonly bool degraded;
        private readonly Func<IRunningContext, CultureInfo, string> directlyHandler;

        private CultureTextCollection designings;
        private List<MultilingualText> candidates;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="host"></param>
        public MetaMultilingualText(IMetaModel host) : this(host, DISPLAY_NAME)
        {
        }

        /// <summary>
        /// 元模型的多语言文本
        /// </summary>
        /// <param name="host"></param>
        /// <param name="property"></param>
        public MetaMultilingualText(IMetaModel host, string property)
        {
            ArgumentValidation.CheckNull(nameof(host), host);
            ArgumentValidation.CheckNull(nameof(property), property);
            this.host = host;
            this.property = property;
        }

        /// <summary>
        /// 元模型的多语言文本（降级为普通多语言文本，仅用于内置模型与元模型并存时提供统一接口）
        /// </summary>
        /// <param name="directlyHandler"></param>
        public MetaMultilingualText(Func<IRunningContext, CultureInfo, string> directlyHandler)
        {
            ArgumentValidation.CheckNull(nameof(directlyHandler), directlyHandler);
            degraded = true;
            this.directlyHandler = directlyHandler;
        }

        /// <summary>
        /// 宿主元模型
        /// </summary>
        public IMetaModel Host
        {
            get { return host; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name ??= Combine(host, property); }
        }

        /// <summary>
        /// 设计时临时存放资源文本的容器类
        /// </summary>
        public CultureTextCollection Designings
        {
            get { return designings ??= new CultureTextCollection(); }
        }

        /// <summary>
        /// 加入候选文本，后加入的排在前面
        /// </summary>
        /// <param name="candidate"></param>
        /// <returns></returns>
        public MetaMultilingualText AddCandidate(MultilingualText candidate)
        {
            ArgumentValidation.CheckNull(nameof(candidate), candidate);
            (candidates ??= new List<MultilingualText>()).Insert(0, candidate);
            return this;
        }

        #region 设计时方法，用于精确判断预置文本和元数据文本，减少不必要的元数据

        /// <summary>
        /// 设计时获取元数据资源文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public string DesigningGetMeta(IRunningContext runningContext)
        {
            return DesigningGetMeta(runningContext, CultureInfo.CurrentUICulture);
        }

        /// <summary>
        /// 设计时获取元数据资源文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public string DesigningGetMeta(IRunningContext runningContext, CultureInfo culture)
        {
            IPrimaryMetaModel primary = MetaUtil.NullSafeGetPrimary(host);
            if (primary == null)
            {
                return null;
            }

            MetaResource metaResource;
            if (MetaResourceManager.GetManager(runningContext.Kernel).GetCulture(culture).TryGet(runningContext, primary, out metaResource))
            {
                return metaResource.GetString(Name);
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string DesigningGetCandidate(IRunningContext runningContext)
        {
            return GetCandidate(runningContext, CultureInfo.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public string DesigningGetCandidate(IRunningContext runningContext, CultureInfo culture)
        {
            return GetCandidate(runningContext, culture);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            if (degraded)
            {
                return directlyHandler(runningContext, culture);
            }

            IPrimaryMetaModel primary = MetaUtil.NullSafeGetPrimary(host);
            if (primary == null)
            {
                return null;
            }

            // 优先使用设计中
            if(designings != null)
            {
                CultureText ct;
                if (designings.TryGet(culture, out ct))
                {
                    if (!string.IsNullOrEmpty(ct.Text))
                    {
                        return ct.Text;
                    }
                }
            }

            MetaResource metaResource;
            if (MetaResourceManager.GetManager(runningContext.Kernel).GetCulture(culture).TryGet(runningContext, primary, out metaResource))
            {
                return metaResource.GetString(Name) ?? GetCandidate(runningContext, culture);
            }
            return GetCandidate(runningContext, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string GetCandidate(IRunningContext runningContext, CultureInfo culture)
        {
            if (candidates == null || candidates.Count == 0)
            {
                return null;
            }

            foreach (MultilingualText candidate in candidates)
            {
                string result;
                if ((result = candidate.Get(runningContext, culture)) != null)
                {
                    return result;
                }
            }
            return null;
        }

        #region 新增或修改

        /// <summary>
        /// 新增或修改
        /// </summary>
        /// <param name="runningContext"></param>
        public void Set(IRunningContext runningContext)
        {
            foreach (CultureInfo cultureInfo in runningContext.Service<IGlobalService>().Model.Cultures)
            {
                Set(runningContext, cultureInfo);
            }
        }

        /// <summary>
        /// 新增或修改
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        public void Set(IRunningContext runningContext, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(culture), culture);

            if (degraded)
            {
                return;
            }

            if (designings == null)
            {
                return;
            }

            CultureText cultureText;
            if (!designings.TryGet(culture, out cultureText))
            {
                return;
            }

            runningContext.Execute(new SetCommand(this, culture.LCID, cultureText.Text));
        }

        /// <summary>
        /// 创建新增或修改命令
        /// </summary>
        /// <returns></returns>
        public ICommand CreateSetCommand()
        {
            return new SetCommandWrapper(this);
        }

        #endregion

        #region 删除

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Delete(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);

            if (degraded)
            {
                return;
            }

            IPrimaryMetaModel primary = MetaUtil.NullSafeGetPrimary(host);
            if (primary == null)
            {
                return;
            }

            MetaStoreType storeType = runningContext.Kernel.DesignStoreType;
            if (storeType == MetaStoreType.None)
            {
                // 设计不可用时仍按基础级读取既有资源，避免运行时多语言读取失败
                storeType = MetaStoreType.Basic;
            }

            MetaItem metaItem = MetaUtil.Get(runningContext, storeType, primary.MetaPath, true);
            foreach (int lcid in metaItem.Cultures)
            {
                runningContext.Execute(new DeleteCommand(this, lcid));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        public void Delete(IRunningContext runningContext, CultureInfo culture)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("culture", culture);

            if (degraded)
            {
                return;
            }

            runningContext.Execute(new DeleteCommand(this, culture.LCID));
        }

        #endregion

        #region 内嵌类 - 设置命令（采用命令时为了实现回滚时清空缓存）

        /// <summary>
        /// 
        /// </summary>
        private sealed class SetCommandWrapper : AbstractCommand
        {
            private readonly MetaMultilingualText text;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="text"></param>
            public SetCommandWrapper(MetaMultilingualText text)
            {
                this.text = text;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                text.Set(RunningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class SetCommand : AbstractUndoableCommand
        {
            private readonly MetaMultilingualText text;
            private readonly int lcid;
            private readonly string value;
            private MetaResource metaResource;
            private MetaResourceStringItem metaResourceItem;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="text"></param>
            /// <param name="lcid"></param>
            /// <param name="value"></param>
            public SetCommand(MetaMultilingualText text, int lcid, string value)
            {
                this.text = text;
                this.lcid = lcid;
                this.value = value;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                IPrimaryMetaModel primary = MetaUtil.NullSafeGetPrimary(text.Host);
                if (primary == null)
                {
                    return;
                }

                metaResource = MetaResourceManager.GetManager(Kernel).GetCulture(lcid).Ensure(RunningContext, primary);

                if (string.IsNullOrEmpty(value))
                {
                    // 删除
                    metaResource.Items.Delete(text.Name);
                    if (metaResource.Items.Count == 0)
                    {
                        Execute(MetaUtil.CreateDeleteCommand(RunningContext, metaResource.ToMetaItem(lcid)));
                        return;
                    }
                }
                else
                {
                    metaResourceItem = new MetaResourceStringItem(text.Name);
                    metaResourceItem.Value = value;
                    metaResource.Items.Set(metaResourceItem);
                }
                Execute(MetaUtil.CreateSetCommand(RunningContext, metaResource.ToMetaItem(lcid)));
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Undo()
            {
                if (metaResource == null || metaResourceItem == null)
                {
                    return;
                }
                metaResource.Items.Delete(metaResourceItem.Name);
            }
        }

        #endregion

        #region 内嵌类 - 删除命名（采用命令是为了实现回滚时清空缓存）

        /// <summary>
        /// 
        /// </summary>
        private sealed class DeleteCommand : AbstractUndoableCommand
        {
            private readonly MetaMultilingualText text;
            private readonly int lcid;
            private MetaResource metaResource;
            private MetaResourceItem metaResourceItem;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="text"></param>
            /// <param name="lcid"></param>
            public DeleteCommand(MetaMultilingualText text, int lcid)
            {
                this.text = text;
                this.lcid = lcid;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                IPrimaryMetaModel primary = MetaUtil.NullSafeGetPrimary(text.Host);
                if (primary == null)
                {
                    return;
                }

                if (!MetaResourceManager.GetManager(Kernel).GetCulture(lcid).TryGet(RunningContext, primary, out metaResource))
                {
                    return;
                }

                metaResourceItem = metaResource.Items.Delete(text.Name);

                Execute(metaResource.Items.Count == 0
                              ? MetaUtil.CreateDeleteCommand(RunningContext, metaResource.ToMetaItem(lcid))
                              : MetaUtil.CreateSetCommand(RunningContext, metaResource.ToMetaItem(lcid)));
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Undo()
            {
                if (metaResource == null || metaResourceItem == null)
                {
                    return;
                }
                metaResource.Items.Add(metaResourceItem);
            }
        }

        #endregion

        #region 工具类 - 递归

        /// <summary>
        /// 递归新增或修改
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        public static void RecursiveSet(IRunningContext runningContext, IMetaModel model)
        {
            new Recursiver(runningContext, delegate(IRunningContext rc, MetaMultilingualText text) { text.Set(runningContext); }).Recursive(model);
        }

        /// <summary>
        /// 递归删除
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        public static void RecursiveDelete(IRunningContext runningContext, IMetaModel model)
        {
            IPrimaryMetaModel primary = model as IPrimaryMetaModel;
            if (primary != null)
            {
                // 当前模型是主元模型时，直接删除主元模型对应资源，提高效率
                MetaStoreType storeType = runningContext.Kernel.DesignStoreType;
                if (storeType == MetaStoreType.None)
                {
                    // 设计不可用时仍按基础级读取既有资源
                    storeType = MetaStoreType.Basic;
                }
                if (MetaUtil.TryGet(runningContext, storeType, primary.MetaPath, out MetaItem metaItem))
                {
                    foreach (int lcid in metaItem.Cultures)
                    {
                        runningContext.Execute(MetaUtil.CreateDeleteCommand(runningContext, metaItem.CreateResource(lcid)));
                    }
                }
                return;
            }

            // 当前模型是从属元模型时，递归删除模型及子孙模型的多语言文本资源
            new Recursiver(runningContext, delegate(IRunningContext rc, MetaMultilingualText text) { text.Delete(runningContext); }).Recursive(model);
        }

        /// <summary>
        /// 递归器
        /// </summary>
        private sealed class Recursiver
        {
            private readonly IRunningContext runningContext;
            private readonly Action<IRunningContext, MetaMultilingualText> handler;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="handler"></param>
            public Recursiver(IRunningContext runningContext, Action<IRunningContext, MetaMultilingualText> handler)
            {
                this.runningContext = runningContext;
                this.handler = handler;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="model"></param>
            public void Recursive(IMetaModel model)
            {
                Kernel kernel = runningContext.Kernel;
                XmlClass.Recursive(kernel, model, Process);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="instance"></param>
            private void Process(Kernel kernel, XmlClass xmlClass, object instance)
            {
                IMetaModel model = instance as IMetaModel;
                if (model == null)
                {
                    return;
                }

                foreach (PropertyInfo propertyInfo in xmlClass.Type.GetProperties())
                {
                    if (propertyInfo.CanWrite || !typeof (MetaMultilingualText).IsAssignableFrom(propertyInfo.PropertyType))
                    {
                        continue;
                    }

                    MetaMultilingualText text = propertyInfo.GetValue(instance, CUtil.EmptyObjects) as MetaMultilingualText;
                    if (text != null)
                    {
                        handler(runningContext, text);
                    }
                }
            }
        }

        #endregion

        #region 工具类

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        private static string Combine(IMetaModel metaModel, string property)
        {
            if (metaModel is IPrimaryMetaModel)
            {
                return property;
            }
            return MetaUtil.CombineSeconaryPath(MetaUtil.BuildPath((ISecondaryMetaModel) metaModel), property);
        }

        #endregion
    }
}