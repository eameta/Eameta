using System.Collections.Generic;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractFieldBfieldExpressionShortcutSelect<TF> : AbstractNativeBfieldExpressionShortcutSelect<TF> where TF : AbstractFieldBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!Bfield.EntityField.IsCompatible(field))
            {
                return;
            }

            VariableExpression variableExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!Bfield.EntityField.IsCompatible(field))
            {
                return;
            }

            VariableExpression variableExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatch(IParameter parameter)
        {
            return Bfield.EntityField.DataType.IsMatched(parameter.GetDataType(RunningContext));
        }
    }
}
