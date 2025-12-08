using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Operational;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MutateOperationFilter : OperationFilter
    {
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
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public override void AppendArgs(Kernel kernel, Stack<string> args)
        {
            base.AppendArgs(kernel, args);
            args.Push(EntityName??String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public override void LoadArgs(Kernel kernel, Stack<string> args)
        {
            base.LoadArgs(kernel, args);
            EntityName = args.Pop();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, Operation operation)
        {
            if (!operation.IsApi || !(operation is AddOperation || operation is ModifyOperation || operation is DeleteOperation))
            {
                return false;
            }
            return String.IsNullOrEmpty(EntityName) || ((BentityOperation)operation).EntityName == EntityName;
        }
    }
}
