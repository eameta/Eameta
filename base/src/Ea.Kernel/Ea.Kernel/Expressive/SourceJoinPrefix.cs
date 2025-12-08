using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SourceJoinPrefix
    {
        private readonly string sourcePrefix;
        private readonly string joinPrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        public SourceJoinPrefix(string sourcePrefix, string joinPrefix)
        {
            this.sourcePrefix = sourcePrefix;
            this.joinPrefix = joinPrefix;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get { return sourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get { return joinPrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return VariableName.BuildVariablePrefix(SourcePrefix, JoinPrefix);
        }
    }
}
