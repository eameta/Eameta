using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话表规格
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("6e576d03-a43e-4bc7-8f45-82990d44564e")] //036d576e3ea4c74b8f4582990d44564e
    public sealed class IdentityBentitySpec : AbstractIdentityBentitySpec
    {
        DataItemResource runningDataItemResource;

        /// <summary>
        /// 登录后估值常用数据项资源
        /// </summary>
        public DataItemResource RunningDataItemResource
        {
            get => runningDataItemResource ??= CreateRunningDataItemResource();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private DataItemResource CreateRunningDataItemResource()
        {
            return DataItemResource.Create<Edata>(false, Id, nameof(Identity), nameof(Identity))
                .AddSpecs(Bentity.ToSpecs())
                .AddSpec(typeof(DataItemResourceEnvironmental), DataItemResourceEnvironmental.Instance)
                .AddDisplayName((_) => Resources.TypeRes_Ea_Authentication_IdentityBentitySpec_RunningDataItemResource);
        }
    }
}
