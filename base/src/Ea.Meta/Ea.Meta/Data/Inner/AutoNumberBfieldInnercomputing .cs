using Ea.Data.AutoNumerical;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 自动编号交互计算
    /// </summary>
    public sealed class AutoNumberBfieldInnercomputing : AbstractInnercomputing
    {
        readonly AutoNumber autoNumber;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intercomputation"></param>
        public AutoNumberBfieldInnercomputing(AutoNumber autoNumber)
            : base(autoNumber.MetaPath, autoNumber.DependEntityFieldBits, autoNumber.Bfield.EntityFields)
        {
            this.autoNumber = autoNumber;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return autoNumber.Bfield.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            AutoNumberBfield bfield = autoNumber.Bfield;
            if (data.Status == DataStatus.Deleting || !string.IsNullOrEmpty(data.GetString(bfield.EntityField.Name)))
            {
                return;
            }

            data[bfield.EntityField.Name] = autoNumber.Evaluate(runningContext, data);
        }
    }
}
