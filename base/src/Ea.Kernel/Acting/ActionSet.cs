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
using System.Threading.Tasks;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 动作集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bd0e7703-f876-419a-9140-693eb99d8b3b")] //03770ebd76f89a419140693eb99d8b3b
    public sealed class ActionSet : SecondaryMetaModel, IXmlIgnoreDynamic
    {
        bool? isAsync;
        private ActionCollection actions;

        ExpressionResource expressionResourceWithDataSources;
        bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public ActionSet()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        public ActionSet(IMetaModel parent)
        {
            SetParentMetaModel(parent);
        }

        /// <summary>
        /// 动作集合
        /// </summary>
        public ActionCollection Actions
        {
            get { return actions ??= new ActionCollection(this); }
        }

        #region 获取全部动作（包括所有下级动作）

        /// <summary>
        /// 获取全部动作（包括所有下级动作）
        /// </summary>
        /// <returns></returns>
        public List<Action> GetDescendants()
        {
            List<Action> descendants = new List<Action>();
            AddToDescendants(descendants);
            return descendants;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="descendants"></param>
        private void AddToDescendants(List<Action> descendants)
        {
            if (Actions.Count == 0)
            {
                return;
            }

            foreach (Action action in Actions)
            {
                descendants.Add(action);
                if (action.Children != null)
                {
                    action.Children.AddToDescendants(descendants);
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IMetaModel Parent
        {
            set => SetParentMetaModel(value);
        }

        /// <summary>
        /// 是否异步执行，默认为false，即同步执行
        /// </summary>
        [XmlIgnore]
        public bool IsAsync
        {
            get => isAsync ?? (ParentModel is ActionSet parent ? parent.IsAsync : false);
            set
            {
                isAsync = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        [XmlIgnore]
        public string IsAsyncDisplayName
        {
            get => IsAsync ? Resources.TypeRes_Ea_Acting_ActionSet_IsAsync_true : Resources.TypeRes_Ea_Acting_ActionSet_IsAsync_false;
        }

        /// <summary>
        /// 指定动作类型是否匹配
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="actionType"></param>
        /// <returns></returns>
        public bool IsMatch(Kernel kernel, Type actionType)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(actionType), actionType);
            return IsAsync || !ActionManager.GetManager(kernel).IsAsync(actionType);
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty
        {
            get => Actions.Count == 0;
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Func<ExpressionResource> ParentExpressionResourceHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => ParentExpressionResourceHandler?.Invoke() ?? ParentModel?.ExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource ExpressionResourceWithDataSources => expressionResourceWithDataSources ?? ExpressionResource;

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void EnsureInitialized(IRunningContext runningContext)
        {
            if (!initialized)
            {
                Initialize(runningContext);
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            // 确保表达式资源
            _ = ExpressionResource;
            Actions.InternalInitialize(runningContext);
            initialized = true;
        }

        #endregion

        #region 执行

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        public void Execute(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (IsEmpty)
            {
                return;
            }

            EnsureInitialized(runningContext);
            foreach(Action action in Actions)
            {
                action.Execute(runningContext, expressionContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public async Task ExecuteAsync(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (IsEmpty)
            {
                return;
            }

            EnsureInitialized(runningContext);
            foreach (Action action in Actions)
            {
                await action.ExecuteAsync(runningContext, expressionContext);
            }
        }

        #endregion

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            (MetaModelDependentLevel, IMetaModel) breakable = default;
            foreach (Action action in Actions)
            {
                (level, model) = ((ISecondaryMetaModel)action).ParseDependant(runningContext, targetModel);
                if (level == MetaModelDependentLevel.Strong)
                {
                    return (level, model);
                }
                else if (breakable != default && level == MetaModelDependentLevel.Breakable)
                {
                    breakable = (level, model);
                }
            }

            if (breakable != default)
            {
                return breakable;
            }

            return (MetaModelDependentLevel.None, this);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(PropertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (IsEmpty)
            {
                return runningContext.Resource.GetString(UsualText.Empty);
            }
            return $"{Actions.Count}个动作";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        public void Recurse(Action<Action> handler)
        {
            foreach (Action action in Actions)
            {
                handler(action);
                action.Children.Recurse(handler);
            }
        }
    }
}
