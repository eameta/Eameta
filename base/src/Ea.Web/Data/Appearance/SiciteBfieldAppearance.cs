using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f5d67403-b231-481e-9395-dadd965c8bc8")] //0374d6f531b21e489395dadd965c8bc8
    public sealed class SiciteBfieldAppearance : BfieldAppearance<AbstractSiciteBfield>
    {

        /// <summary>
        /// 
        /// </summary>
        public SiciteBfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public SiciteBfieldAppearance(AbstractSiciteBfield bfield): base(bfield)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static SiciteBfieldAppearance GetSiciteBfieldAppearance(IRunningContext runningContext, AbstractSiciteBfield bfield)
        {
            return (SiciteBfieldAppearance) Get(runningContext, (Bfield) bfield);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="siciteBfieldAppearance"></param>
        /// <returns></returns>
        public static bool TryGetSiciteBfieldAppearance(IRunningContext runningContext, AbstractSiciteBfield bfield, out SiciteBfieldAppearance siciteBfieldAppearance)
        {
            BfieldAppearance bfieldAppearance;
            if (TryGet(runningContext, bfield, out bfieldAppearance))
            {
                siciteBfieldAppearance = (SiciteBfieldAppearance) bfieldAppearance;
                return true;
            }

            siciteBfieldAppearance = null;
            return false;
        }
    }
}
