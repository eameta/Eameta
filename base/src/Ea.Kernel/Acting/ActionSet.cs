using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Meta;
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
        public override ExpressionResource ExpressionResource => base.ExpressionResource ?? ParentModel?.ExpressionResource;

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        public void Execute(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            EnsureInitialized(runningContext);
            foreach(Action action in Actions)
            {
                action.Execute(runningContext, expressionContext);
            }
        }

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
    }
}
