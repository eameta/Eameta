using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CustomSetCommand: AbstractCommand
    {
        private readonly Custom custom;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="custom"></param>
        public CustomSetCommand(Custom custom)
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
            CustomItem customItem = new CustomItem(CustomUtil.Combine(customProvider.BasePath, custom.RelativePath));
            ISerializationCustom plainCustom = custom as ISerializationCustom;
            if (plainCustom != null)
            {
                customItem.Content = plainCustom.Serialize(Kernel);
            }
            else
            {
                customItem.Content = XmlUtil.Serialize(Kernel, custom);
            }
            RunningContext.Actuator<CustomAccessObject>().Set(customItem);
            Service<ICustomService>().RemoveCache(customItem.Path);
        }
    }
}
