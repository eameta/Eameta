using System.Runtime.InteropServices;
using Ea.Authentication.Configuration;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("eed67403-acf9-4784-ae3f-20e63662e11f")] //0374d6eef9ac8447ae3f20e63662e11f
    internal sealed class LoginableSpecializationItemAdd : AbstractLoginableSpecializationItemEdit
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new LoginableSpecializationItem());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        protected override void Save(object sender, ButtonEventArgs args)
        {
            Collect();
            LoginableSpecializationItem item = DataContext.Get<LoginableSpecializationItem>();
            Collect(item);
            AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
            ac.LoginableSpecialization.Items.Add(item);
            Transact($"设置配置：为“{GetString<AuthenticationConfiguration>()}”添加“{GetString<LoginableSpecializationItem>()}({item.GetLoginableName(RunningContext)})”。", ac.Save);
        }
    }
}