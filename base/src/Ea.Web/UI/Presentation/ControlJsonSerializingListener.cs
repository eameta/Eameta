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

using Ea.Json;
using Ea.Xml;
using System;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ControlJsonSerializingListener : AbstractJsonSerializingListener
    {
        /// <summary>
        /// 
        /// </summary>
        public override bool IsInvokeCustomSerializing
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        public override void CustomSerialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonNode json, object instance)
        {
            JsonObject jsonD = json.AsObject();

            Control control = instance as Control;
            if (control != null)
            {
                // 动态布局，不继续序列化子控件
                if (control.DynamicPresence != Comb.Empty)
                {
                    jsonD.AddValue(nameof(Control.DesignId), Plain.Serialize(control.DesignId));
                    if (!string.IsNullOrEmpty(control.DesignTitle))
                    {
                        jsonD.AddValue(nameof(Control.DesignTitle), control.DesignTitle);
                    }
                    jsonD.AddValue(nameof(Control.DynamicPresence), control.DynamicPresence);
                    xmlClass.WriteTypeId(serializer, jsonD);
                    return;
                }

                // 引用布局，不继续序列化子控件
                if (control.ReferencingPresenceKey != null)
                {
                    jsonD.AddValue(nameof(Control.DesignId), Plain.Serialize(control.DesignId));
                    if (!string.IsNullOrEmpty(control.DesignTitle))
                    {
                        jsonD.AddValue(nameof(Control.DesignTitle), control.DesignTitle);
                    }
                    jsonD.AddValue(nameof(Control.ReferencingPresenceKey), kernel.Plain.Serialize(control.ReferencingPresenceKey));
                    xmlClass.WriteTypeId(serializer, jsonD);
                    return;
                }
            }

            xmlClass.Serialize(kernel, serializer, jsonD, instance);
        }
    }
}