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

using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EntityFieldEdit: Control
    {
        readonly HtmlInputString input;
        readonly HtmlTextArea textArea;

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldEdit()
        {
            Controls.Add(input = new HtmlInputString());
            Controls.Add(textArea = new HtmlTextArea());
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldName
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

            input.Visible = false;
            textArea.Visible = false;

            Entity entity = GetEntity(EntityName);
            EntityField field = entity.Fields[FieldName];
            Edata data = DataContext.Get<Edata>();
            if (field.IsMultiple())
            {
                textArea.InitialValue = data.GetString(FieldName);
                textArea.Visible = true;
            }
            else
            {
                input.InitialValue = Kernel.Plain.Serialize(data[FieldName]);
                input.Visible = true;
                if (field.DataType is BooleanType)
                {
                    input.DataList.Add(new ControlDataItem<string>(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.TrueFalse, true), Plain.Serialize(true)));
                    input.DataList.Add(new ControlDataItem<string>(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.TrueFalse, false), Plain.Serialize(false)));
                }
                else if (field.DataType is CombType)
                {
                    input.DataList.Add(new ControlDataItem<string>(Plain.Serialize(Comb.Empty)));
                }
                else if (field.DataType is DateTimeType)
                {
                    input.DataList.Add(new ControlDataItem<string>(Plain.Serialize(DateTimeType.Default.MinValue)));
                    input.DataList.Add(new ControlDataItem<string>(Plain.Serialize(DateTimeType.Default.MaxValue)));
                }
                else if (field.DataType is Int32Type)
                {
                    if (entity.IntCites.TryFindByField(FieldName, out EntityIntCite intCite))
                    {
                        foreach(Edata itemData in IntIdUtil.GetAll(RunningContext, intCite.TargetEntityName, false))
                        {
                            input.DataList.Add(new ControlDataItem<string>(itemData.GetToken(Kernel), Plain.Serialize(itemData.IntId)));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = DataContext.Get<Edata>();
            EntityField field = data.Entity.Fields[FieldName];
            if (field.IsMultiple())
            {
                data[FieldName] = Kernel.Plain.Deserialize(field.DataType.NetType, textArea.GetPostBackValue());
            }
            else
            {
                data[FieldName] = Kernel.Plain.Deserialize(field.DataType.NetType, input.GetPostBackValue());
            }
        }
    }
}
