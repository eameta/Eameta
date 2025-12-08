using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldFormatter<TM, TF>: IBfieldFormatter where TM: IMedia where TF : Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Type MediaType
        {
            get { return typeof(TM); }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type BfieldType
        {
            get { return typeof (TF); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="media"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        string IBfieldFormatter.Format(IRunningContext runningContext, IMedia media, Bfield bfield, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(media), media);
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            ArgumentValidation.CheckNull(nameof(data), data);
            return Format(runningContext, (TM) media, (TF) bfield, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="media"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected abstract string Format(IRunningContext runningContext, TM media, TF bfield, Edata data);
    }
}
