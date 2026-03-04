using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CustomDeleteCommand: AbstractCommand
    {
        private readonly Custom custom;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="custom"></param>
        public CustomDeleteCommand(Custom custom)
        {
#if DEBUG
            Debug.AssertIsNotNull(custom);
#endif
            this.custom = custom;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            CustomProvider customProvider = ((CustomService)Service<ICustomService>()).ProviderManager.GetProvider(custom.GetType());
            string path = CustomUtil.Combine(customProvider.BasePath, custom.RelativePath);
            RunningContext.Actuator<CustomAccessObject>().Delete(path);
            Service<ICustomService>().RemoveCache(path);
        }
    }
}
