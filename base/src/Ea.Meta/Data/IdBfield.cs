using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("3ad67403-425a-4642-ab6d-a5c6cae96363")] //0374d63a5a424246ab6da5c6cae96363
    public sealed class IdBfield : AbstractCombBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public IdBfield()
        {
            DisplayName.AddCandidate(new ObjectMultilingualText(typeof(IdBfield)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public IdBfield(string name, string entityFieldName): this()
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(entityFieldName), entityFieldName);
            Name = name;
            EntityFieldName = entityFieldName;
            EnableQuery = false;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public override bool EnableQuery
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsEmptiable
        {
            get => false;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetSourcePrefix"></param>
        /// <param name="targetJoinPrefix"></param>
        /// <returns></returns>
        public override Expression CreateEqCondition(string sourcePrefix, string joinPrefix, AbstractNativeBfield targetBfield, string targetSourcePrefix, string targetJoinPrefix)
        {
            IdBfield targetIdBfield = targetBfield as IdBfield;
            if (targetIdBfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityFieldName)),
                                                new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetIdBfield.EntityFieldName)));
            }

            AbstractSiciteBfield targetSiciteBfield = targetBfield as AbstractSiciteBfield;
            if (targetSiciteBfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityFieldName)),
                                                new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetSiciteBfield.EntitySicite.LocalIdFieldName)));
            }

            AbstractBiciteBfield targetBiciteBfield = targetBfield as AbstractBiciteBfield;
            if (targetBiciteBfield != null)
            {
                return new AndExpression(new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetBiciteBfield.EntityBicite.LocalIdFieldName))),
                                                 new EqExpression(ValueExpression.Create(Parent.Entity.Sn),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetBiciteBfield.EntityBicite.LocalTargetFieldName))));
            }

            throw new NotSupportedException(targetBfield.GetType().Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if (!base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            if (data.GetComb(EntityField.Name) == Comb.Empty)
            {
                if (silence)
                {
                    return false;
                }
                else
                {
                    throw BentityValidatingException.Create(runningContext, "主键不能为空", data.DataKey, Name);
                }
            }

            return true;
        }

    }
}
