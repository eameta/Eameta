using Ea.Data.Island;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据岛式数据调序把手控件
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Island))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("385c8903-a040-4e09-83e0-9ff23ebd3b07")] //03895c3840a0094e83e09ff23ebd3b07
    public sealed class IslandEdataSortableHandle: AbstractHtmlContainerElementControl, IEntityControl
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandEdataSortableHandle(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Entity))]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = DataContext.Get<Edata>();
            AddAttribute("ea-data-id", data.Id.ToString());
        }
    }
}
