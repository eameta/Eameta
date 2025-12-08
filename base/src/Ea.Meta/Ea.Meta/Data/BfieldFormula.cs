using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 字段公式
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c7d57403-736b-404b-b6dc-44a19b28ee13")] //0374d5c76b734b40b6dc44a19b28ee13
    public sealed class BfieldFormula: IXmlIgnoreDynamic
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractNativeBfield Parent
        {
            get;
            internal set;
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
        /// 公式表达式
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return Expression.IsNullOrEmpty(Expression); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesignPrompt(IRunningContext runningContext)
        {
            if (IsEmpty)
            {
                return String.Empty;
            }

            return Expression?.GetDisplayPlain(runningContext, Parent.Parent.GetDynamicExpressionResource(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal JoinFieldBits GetDependentFields(IRunningContext runningContext)
        {
            Entity entity = Parent.Parent.Entity;
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            ExpressionResource expressionResource = entity.ExpressionResource;
            return EntityVariable.GetFieldBits(entityConfigurator, expressionResource, string.Empty, Expression);
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }
    }
}
