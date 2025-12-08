using System;
using System.Collections.Generic;
using System.Text;
using Ea.Authentication.Configuration;
using Ea.Data;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LoginableInitialization: IFunctionInitialization
    {
        /// <summary>
        /// 是否需要执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsAvailiable(IRunningContext runningContext)
        {
            LoginableBentitySpec loginableSpecification = runningContext.Service<IBentitySpecService>().GetValid<LoginableBentitySpec>();
            if (loginableSpecification.Bentity == null)
            {
                return false;
            }

            int loginableCount = runningContext.Actuator<IDao>().Count(loginableSpecification.EntityName);
            return loginableCount == 0;
        }

        /// <summary>
        /// 执行初始化动作
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            LoginableBentitySpec loginableSpecification = runningContext.Service<IBentitySpecService>().GetValid<LoginableBentitySpec>();
            Entity entity = loginableSpecification.Bentity.Entity;

            Edata loginable = new Edata(entity);
            loginable.SetId(Comb.NewComb());
            loginable[loginableSpecification.LoginNameBfield.EntityFieldName] = "admin";
            loginable[loginableSpecification.PasswordBfield.EntityFieldName] = loginableSpecification.PasswordBfield.EncryptPretreated(runningContext, loginable, loginableSpecification.PasswordBfield.Pretreat(runningContext, string.Empty));
            runningContext.Actuator<IDao>().Save(loginable);

            // 默认管理员身份
            AuthenticationConfiguration authenticationConfiguration = runningContext.Kernel.Configuration.GetSection<AuthenticationConfiguration>(new AuthenticationConfiguration().SectionName);
            LoginableSpecializationItem loginableSpecializationItem = new LoginableSpecializationItem();
            loginableSpecializationItem.LoginableId = loginable.Id;
            loginableSpecializationItem.IsSuperAdministrators = true;
            loginableSpecializationItem.IsAdministrators = true;
            loginableSpecializationItem.IsDesigners = true;
            authenticationConfiguration.LoginableSpecialization.Items.Add(loginableSpecializationItem);
            authenticationConfiguration.Save(runningContext);
        }
    }
}
