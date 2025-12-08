using System;
using System.Reflection;
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Expressive;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LongTextBfieldLengthInnercomputing: AbstractInnercomputing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="dependentFields"></param>
        internal LongTextBfieldLengthInnercomputing(AbstractLongTextBfield bfield, JoinEntityFieldBits dependentFields)
            : base(MetaUtil.BuildPath(bfield) + "|" + nameof(AbstractLongTextBfield.LengthBfield), dependentFields, bfield.EntityFields)
        {
            Bfield = bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractLongTextBfield Bfield
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{runningContext.Kernel.Resource.GetString(typeof(AbstractLongTextBfield))??nameof(AbstractLongTextBfield)}/{Bfield.GetDesigningDisplayName(runningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningPrompt(IRunningContext runningContext)
        {
            return Bfield.GetDesigningPrompt(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            if (data.Status == DataStatus.Deleting)
            {
                return;
            }

            int length = data.GetString(Bfield.EntityFieldName).Length;
            Bfield.LengthBfield.SetValue(data, length);
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void ExecuteWithoutIsland(IRunningContext runningContext, Edata data)
        {
            int length = data.GetString(Bfield.EntityFieldName).Length;
            Bfield.LengthBfield.SetValue(data, length);
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }
    }
}
