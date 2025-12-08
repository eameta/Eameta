using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("93056d03-8549-481d-95a3-9b03629f6012")] //036d059349851d4895a39b03629f6012
    public sealed class TreeChildrenReorderHyperlink : AbstractHtmlA
    {
        private string entityName;
        private string dataName;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 数据项名
        /// </summary>
        [PropertyDesigner]
        public string DataName
        {
            get { return dataName; }
            set { dataName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ResponderKey ResponderKey
        {
            get { return base.ResponderKey; }
            set { base.ResponderKey = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            Entity entity = GetEntity(EntityName);
            if (entity.Tree == null)
            {
                Visible = false;
                return;
            }
            Parameters.Add(TreeChildrenReorder.PARAM_ENTITY, entity.Sn);

            if (DataContext.Contains<Edata>(DataName))
            {
                Edata data = DataContext.Get<Edata>(DataName);
                if (data.GetInt32(entity.Tree.ChildCountFieldName) <= 1)
                {
                    Visible = false;
                    return;
                }
                Parameters.Add(TreeChildrenReorder.PARAM_PARENT, data.Id);
            }

            if (ResponderKey.IsEmpty)
            {
                ResponderKey = Responder.Get<TreeChildrenReorder>(RunningContext).Key;
            }
        }
    }
}