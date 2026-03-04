using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(QueryConditions))]
    [XmlSerializable]
    [GuidAttribute("787a7e03-a204-43b1-91a0-ffd0edf165df")] //037e7a7804a2b14391a0ffd0edf165df
    public sealed class QueryConditions
    {
        private QueryKeyConditionsCollection conditions;

        /// <summary>
        /// 
        /// </summary>
        public QueryConditions()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public QueryConditions(string entityName)
        {
            EntityName = entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return FixedCondition == null && Conditions.Count == 0; }
        }

        /// <summary>
        /// 固定条件（比如外部传入页面的条件）
        /// </summary>
        public Expression FixedCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public QueryKeyConditionsCollection Conditions
        {
            get => conditions ??= new QueryKeyConditionsCollection();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Expression BuildCondition()
        {
            Expression result = FixedCondition;
            foreach (QueryKeyConditions keyConditions in Conditions)
            {
                foreach (Expression condition in keyConditions)
                {
                    result = Expression.And(result, condition);
                }
            }
            return result;
        }
    }
}