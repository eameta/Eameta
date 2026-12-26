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

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// Json组装节点基类
    /// </summary>
    public abstract class JsonBuildingNode : SecondaryMetaModelWithCombIdentified
    {
        JsonBuildingNodeDataSources dataSources;
        private JsonBuildingNode parent;
        private JsonBuildingNodeCollection children;

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JsonBuildingNode Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 数据源
        /// </summary>
        public JsonBuildingNodeDataSources DataSources
        {
            get { return dataSources ??= new JsonBuildingNodeDataSources() { JsonBuildingNode = this }; }
            set
            {
                if (value != null)
                {
                    value.JsonBuildingNode = this;
                }
                dataSources = value;
            }
        }

        /// <summary>
        /// 节点类型
        /// </summary>
        public virtual JsonBuildingNodeType NodeType
        {
            get;
        }

        /// <summary>
        /// 是否要求有属性
        /// </summary>
        public bool IsRequireProperty
        {
            get
            {
                return (Parent != null && Parent.NodeType == JsonBuildingNodeType.Dictionary);
            }
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 属性（父级为Dictionary类型节点时有效）
        /// </summary>
        public string Property
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式型属性（父级为Dictionary类型节点时有效）
        /// </summary>
        public Expression ExpressionProperty
        {
            get;
            set;
        }

        /// <summary>
        /// 初始内容
        /// </summary>
        [XmlElement(false)]
        public string Initial
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private DynamicText InitialDynamicText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract string GetNodeValueDisplayName();

        /// <summary>
        /// 子节点
        /// </summary>
        public JsonBuildingNodeCollection Children
        {
            get { return children ??= new JsonBuildingNodeCollection(this); }
        }

        /// <summary>
        /// 收集节点引用的来源字段；子类覆写以补充自身字段引用，并应调用基类处理先决条件与子节点
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        public virtual void CollectSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            if (sourceFieldBits == null)
            {
                return;
            }
            MergeExpressionSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix, Precondition, ExpressionProperty);
            if (!DataSources.IsEmpty)
            {
                // 已确认长期接受保守全字段策略：DataSources 内嵌套数据源引用无法静态精确枚举，统一合并全部来源字段，避免漏监听与漏加载 LOB
                MergeAllSourceFieldBits(sourceFieldBits);
            }
            foreach (JsonBuildingNode child in Children)
            {
                child.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            }
        }

        /// <summary>
        /// 保守合并全部来源字段
        /// </summary>
        /// <param name="sourceFieldBits"></param>
        protected void MergeAllSourceFieldBits(JoinFieldBits sourceFieldBits)
        {
            if (sourceFieldBits == null || sourceFieldBits.Entity == null)
            {
                return;
            }
            sourceFieldBits.AddRange(new JoinSequence(sourceFieldBits.Entity), sourceFieldBits.Entity.Fields);
        }

        /// <summary>
        /// 合并表达式引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="expressions"></param>
        protected void MergeExpressionSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix, params Expression[] expressions)
        {
            if (sourceFieldBits == null || expressions == null || expressions.Length == 0)
            {
                return;
            }
            IEntityService entityService = runningContext.Service<IEntityService>();
            foreach (Expression expression in expressions)
            {
                if (!Expression.IsNullOrEmpty(expression))
                {
                    sourceFieldBits.Merge(EntityVariable.GetFieldBits(entityService.Configurator, expressionResource, sourcePrefix, expression));
                }
            }
        }

        #region 数据资源

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource
        {
            get => expressionResource ?? base.ExpressionResource;
        }

        #endregion

        #region 递归获取下级

        /// <summary>
        /// 深度优先遍历获取下级节点
        /// </summary>
        /// <param name="includeSelf"></param>
        /// <returns></returns>
        public IList<JsonBuildingNode> GetDescendants(bool includeSelf)
        {
            List<JsonBuildingNode> descendants = new List<JsonBuildingNode>();
            if (includeSelf)
            {
                RecursiveAddTo(descendants);
            }
            else
            {
                foreach (JsonBuildingNode node in Children)
                {
                    node.RecursiveAddTo(descendants);
                }
            }
            return descendants;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        private void RecursiveAddTo(List<JsonBuildingNode> list)
        {
            list.Add(this);
            foreach(JsonBuildingNode node in Children)
            {
                node.RecursiveAddTo(list);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetLevelIndex()
        {
            return Parent == null ? 0 : Parent.GetLevelIndex() + 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="parentJson"></param>
        /// <returns></returns>
        internal JsonNode BuildInternal(IRunningContext runningContext, ExpressionContext expressionContext, JsonNode parentJson)
        {
            JsonNode result = null;

            List<ExpressionContext> childrenExpressionContexts = null;
            if (DataSources != null && !DataSources.IsEmpty)
            {
                if (DataSources.IsMultiple)
                {
                    childrenExpressionContexts = DataSources.CreateMultiple(runningContext, expressionContext);
                }
                else
                {
                    expressionContext = DataSources.Prepare(runningContext, expressionContext);
                }
            }

            switch (NodeType)
            {
                case JsonBuildingNodeType.Value:
                    BuildValue(runningContext, expressionContext, parentJson);
                    break;

                case JsonBuildingNodeType.Dictionary:
                    result = BuildDictionary(runningContext, expressionContext, parentJson, childrenExpressionContexts);
                    break;

                case JsonBuildingNodeType.Array:
                    result = BuildArray(runningContext, expressionContext, parentJson, childrenExpressionContexts);
                    break;
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="parentJson"></param>
        private void BuildValue(IRunningContext runningContext, ExpressionContext expressionContext, JsonNode parentJson)
        {
            object value = GetValue(runningContext, expressionContext);
            AddToParent(runningContext, expressionContext, parentJson, new JsonValue(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected virtual object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private T Create<T>(IRunningContext runningContext, ExpressionContext expressionContext) where T: JsonNode, new()
        {
            if (string.IsNullOrEmpty(Initial))
            {
                return new T();
            }

            string json = Initial;
            if (InitialDynamicText != null)
            {
                json = InitialDynamicText.Evaluate(runningContext, expressionContext);
            }

            return (T)JsonNode.Parse(json);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="parentJson"></param>
        /// <param name="childrenExpressionContexts"></param>
        /// <returns></returns>
        private JsonObject BuildDictionary(IRunningContext runningContext, ExpressionContext expressionContext, JsonNode parentJson, List<ExpressionContext> childrenExpressionContexts)
        {
            JsonObject childrenJson = Create<JsonObject>(runningContext, expressionContext);
            AddToParent(runningContext, expressionContext, parentJson, childrenJson);

            if (childrenExpressionContexts == null)
            {
                foreach (JsonBuildingNode child in Children)
                {
                    child.BuildInternal(runningContext, expressionContext, childrenJson);
                }
            }
            else
            {
                foreach(ExpressionContext childrenExpressionContext in childrenExpressionContexts)
                {
                    foreach (JsonBuildingNode child in Children)
                    {
                        child.BuildInternal(runningContext, childrenExpressionContext, childrenJson);
                    }
                }
            }

            return childrenJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="parentJson"></param>
        /// <param name="childrenExpressionContexts"></param>
        /// <returns></returns>
        private JsonArray BuildArray(IRunningContext runningContext, ExpressionContext expressionContext, JsonNode parentJson, List<ExpressionContext> childrenExpressionContexts)
        {
            JsonArray childrenJson = Create<JsonArray>(runningContext, expressionContext);
            AddToParent(runningContext, expressionContext, parentJson, childrenJson);

            if (childrenExpressionContexts == null)
            {
                foreach (JsonBuildingNode child in Children)
                {
                    child.BuildInternal(runningContext, expressionContext, childrenJson);
                }
            }
            else
            {
                foreach (ExpressionContext childrenExpressionContext in childrenExpressionContexts)
                {
                    foreach (JsonBuildingNode child in Children)
                    {
                        child.BuildInternal(runningContext, childrenExpressionContext, childrenJson);
                    }
                }
            }
            return childrenJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="parentJson"></param>
        /// <param name="currentJson"></param>
        private void AddToParent(IRunningContext runningContext, ExpressionContext expressionContext, JsonNode parentJson, JsonNode currentJson)
        {
            if (parent == null)
            {
                return;
            }

            if (parentJson is JsonObject)
            {
                string propertyName;
                if (!String.IsNullOrEmpty(Property))
                {
                    propertyName = Property;
                }
                else
                {
                    propertyName = ExpressionProperty.Evaluate<string>(runningContext, expressionContext);
                }
                parentJson.AsObject().Set(propertyName, currentJson);
            }
            else
            {
                parentJson.AsArray().Add(currentJson);
            }
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public virtual void Initialize(IRunningContext runningContext)
        {
            DataSources.Initialize(runningContext);

            ExpressionResource parentExpressionResource;
            if (Parent != null)
            {
                parentExpressionResource = Parent.ExpressionResource;
            }
            else
            {
                parentExpressionResource = ParentModel.ExpressionResource;
            }

            if (!DataSources.IsEmpty)
            {
                expressionResource = new ExpressionResource(parentExpressionResource);
                expressionResource = DataSources.Prepare(runningContext, expressionResource);
            }

            if (!string.IsNullOrEmpty(Initial))
            {
                if (DynamicText.ContainsExpression(Initial))
                {
                    InitialDynamicText = new DynamicText(Initial);
                }
            }

            foreach(JsonBuildingNode child in Children)
            {
                child.Initialize(runningContext);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            if (!string.IsNullOrEmpty(Property))
            {
                builder.Append(Property).Append(":");
            }
            else if (!Expression.IsNullOrEmpty(ExpressionProperty))
            {
                builder.Append(ExpressionProperty).Append(":");
            }

            builder.Append(GetNodeValueDisplayName());
            return builder.ToString();
        }

        #region 元模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            if (ParentModel is JsonBuilding)
            {
                return SecondaryMetaModelPathSegment.Create(nameof(JsonBuilding.RootNode));
            }
            else
            {
                return SecondaryMetaModelPathSegment.Create(nameof(Children), Id);
            }
        }

        #endregion
    }
}
