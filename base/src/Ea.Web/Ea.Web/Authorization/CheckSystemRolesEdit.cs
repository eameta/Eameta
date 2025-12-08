using System.Collections.Generic;
using System.Globalization;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CheckSystemRolesEdit: AbstractCheckBoxList<string>
    {
        /// <summary>
        /// 
        /// </summary>
        public string[] InitialValue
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

            List<ControlDataItem<string>> dataItems = new List<ControlDataItem<string>>();
            foreach (SystemRoles role in EnumUtil.GetSingles(typeof(SystemRoles)))
            {
                dataItems.Add(new ControlDataItem<string>(GetString(role), role.ToString()));
            }
            foreach(string entityName in Service<ISystemRoleService>().MemberEntityNames)
            {
                dataItems.Add(new ControlDataItem<string>(GetBentity(entityName).GetDesigningDisplayName(RunningContext), entityName));
            }
            current.SetMulti(dataItems);

            SetCheckBoxListOptions(current, InitialValue);
        }
    }
}
