using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldFormatter<T>: IBfieldFormatter where T : Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Type BfieldType
        {
            get { return typeof (T); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        string IBfieldFormatter.Format(IRunningContext runningContext, Bfield bfield, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            ArgumentValidation.CheckNull(nameof(data), data);
            return Format(runningContext, (T) bfield, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected abstract string Format(IRunningContext runningContext, T bfield, Edata data);
    }
}
