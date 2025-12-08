using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI.Presentation.Dynamic
{
    /// <summary>
    /// 声明表动态布局的外观项属性的补充设计信息
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class BentityTableDynamicPresenceAppearanceItemAttribute: Attribute
    {
        /// <summary>
        /// 提供器类型，该提供器实现<see cref="ITableDynamicPresenceAppearanceItemProvider"/>接口
        /// </summary>
        public Type ProviderType { get; set; }
    }
}
