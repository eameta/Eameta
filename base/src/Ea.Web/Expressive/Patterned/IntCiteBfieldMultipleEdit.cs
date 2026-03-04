using System.Collections.Generic;
using System.Globalization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IntCiteBfieldMultipleEdit: AbstractCheckBoxList<int>
    {
        /// <summary>
        /// 
        /// </summary>
        public IntCiteBfield Bfield
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            List<ControlDataItem<int>> dataItems = new List<ControlDataItem<int>>();
            foreach (Edata data in Bfield.GetAll(RunningContext))
            {
                dataItems.Add(new ControlDataItem<int>(data.GetToken(Kernel), data.IntId));
            }
            current.SetMulti(dataItems);
        }
    }
}
