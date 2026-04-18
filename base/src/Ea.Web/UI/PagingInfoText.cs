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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable(IgnoreProperties = new string[]
        {
            nameof(HtmlText.Value)
        })]
    [ControlTag(ControlTag.Nav)]
    [DataItemResourceRequirement(typeof(WritablePagingInfo))]
    [DataItemResourceRequirement(typeof(PaginationOptions))]
    [GuidAttribute("bcd77403-0010-4ab1-9c6e-825428f645bf")] //0374d7bc1000b14a9c6e825428f645bf
    public sealed class PagingInfoText: HtmlText
    {
        /// <summary>
        /// 
        /// </summary>
        public PagingInfoText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public PagingInfoText(PagingInfoType type)
        {
            Type = type;
        }

        /// <summary>
        /// 信息类型
        /// </summary>
        public PagingInfoType Type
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

            WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();
            switch(Type)
            {
                case PagingInfoType.Count:
                    Value = Plain.Serialize(pagingInfo.Count);
                    break;

                case PagingInfoType.ItemCount:
                    if (pagingInfo.IsInquiringItemCount || pagingInfo.Value.IsLastPage)
                    {
                        Value = Plain.Serialize(pagingInfo.ItemCount);
                    }
                    else
                    {
                        Value = Plain.Serialize(pagingInfo.ItemCount) + "+";
                    }
                    break;

                case PagingInfoType.Number:
                    Value = Plain.Serialize(pagingInfo.Number);
                    break;

                case PagingInfoType.Size:
                    Value = Plain.Serialize(pagingInfo.Size);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            switch (Type)
            {
                case PagingInfoType.Count:
                    Value = "c";
                    break;

                case PagingInfoType.ItemCount:
                    Value = "i";
                    break;

                case PagingInfoType.Number:
                    Value = "n";
                    break;

                case PagingInfoType.Size:
                    Value = "s";
                    break;
            }

            base.RenderOnDesigning(writer);
        }
    }
}
