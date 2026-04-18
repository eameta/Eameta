// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using Ea.Data.Island;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据岛式数据新增按钮，新增数据到数据岛中
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Island))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("88fb8803-e935-4b56-8071-1c6ec5c5aeb5")] //0388fb8835e9564b80711c6ec5c5aeb5
    public sealed class IslandEdataAddButton: HtmlButton, IEntityControl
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
        /// 指明刷新数据上下文资源标识（不指明则默认刷新当前数据所在的数据上下文）
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(DataResource))]
        public Comb DirtyDataResourceId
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
            // 仅用于Id空数据
            Visible = data.Id.IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            Collect();

            // 这里不用交互式，因为空Id数据已经交互计算过了，重复计算交互会导致数据被清除
            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, false))
            {
                // 另存为有Id数据
                Edata data = DataContext.Get<Edata>();
                data.SetId(Comb.NewComb());
                dataIslandBatcher.Create(data.DataKey, data.ToKeyValuePairs());

                // 清空原空Id数据
                if (DataContext.Contains<PlainDictionary>(nameof(Comb.Empty)))
                {
                    PlainDictionary emptyTemplate = DataContext.Get<PlainDictionary>(nameof(Comb.Empty));
                    dataIslandBatcher.Modify(new DataKey(data.EntitySn, Comb.Empty), emptyTemplate);
                }

                dataIslandBatcher.Commit();
            }

            RunningContext.SaveDataIsland();
            if (DirtyDataResourceId.IsEmpty)
            {
                DirtyDataContext<Edata>();
            }
            else
            {
                DirtyDataContext(DirtyDataResourceId);
            }
            // 提供选择让某层数据上下文重载
            // 更新数据岛，可以注册到上级控件，因为本级控件可能被隐藏
        }
    }
}
