using Ea.Data.Island;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据岛式数据删除按钮，从数据岛中删除数据
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Island))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("88fb8803-b0f1-40b2-8d64-46ef97a0d500")] //0388fb88f1b0b2408d6446ef97a0d500
    public sealed class IslandEdataDeleteButton: HtmlButton, IEntityControl
    {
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
            // Id空数据不允许删除
            Visible = !data.Id.IsEmpty;
            // 采用参数方式，可以避免数据位置变动导致的误删
            Argument = data.DataKey.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            Edata data = DataContext.Get<Edata>();
            DataKey dataKey = Plain.DeserializeDataKey(eventArgument);

            if (dataKey != data.DataKey)
            {
                throw new ArgumentException($"Data mismatching! Post source({eventArgument}) isn't equal to post back target({data.DataKey}).");
            }

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                dataIslandBatcher.Delete(dataKey, data.ToKeyValuePairs());
                dataIslandBatcher.Commit();
            }
            RunningContext.SaveDataIsland();
            DirtyDataContext<Edata>();
        }
    }
}
