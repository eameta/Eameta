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

using Ea.Data;
using Ea.Data.FileStoring;
using Ea.UI;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("16056d03-9fd2-48b9-a896-7223ed0bbaad")] //036d0516d29fb948a8967223ed0bbaad
    public class FileThumb: HtmlImg, IEdataControl
    {
        /// <summary>
        /// 图片加载失败事件
        /// </summary>
        private const string ATTRIBUTE_ONERROR = "onerror";

        private bool? isImage;
        private string extension;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据项标识（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string Src
        {
            get { return base.Src; }
            set { base.Src = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string SrcOriginal
        {
            get => base.SrcOriginal;
            set => base.SrcOriginal = value;
        }

        /// <summary>
        /// 启用服务器端缩放图片
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableServerResize
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata fileData = GetEdata(DataContext);

            // TODO: 如果可以从数据资源中获取字段定义，就可以在设计时进行图片大小限制
            // 实现这个需要改变Named数据资源为任意描述型数据资源，并考虑此种方式对表达式资源传递的影响
            IImageBfield imageBfield = null;
            if (DataContext.Contains<IImageBfield>())
            {
                imageBfield = DataContext.Get<IImageBfield>();
            }

            if (fileData.Id == Comb.Empty)
            {
                return;
            }

            BentityFileBentitySpec bentitySpec = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            extension = fileData.GetString(bentitySpec.ExtensionBfield.EntityField.Name);
            isImage = FileUtil.IsWebImage(extension);

            Alt = fileData.GetString(bentitySpec.NameBfield.EntityFieldName);

            if (isImage.HasValue && isImage.Value == true)
            {
                int width = Width;
                int height = Height;
                int originalWidth = bentitySpec.GetWidth(fileData);
                int originalHeight = bentitySpec.GetHeight(fileData);
                if (ImageUtil.Shrink(originalWidth, originalHeight, width, height, out int newWidth, out int newHeight))
                {
                    width = newWidth;
                    height = newHeight;
                    ActualWidth = width;
                    ActualHeight = height;
                }

                if (EnableServerResize)
                {
                    Src = FileGet.CreateUrl(RunningContext, fileData, width: width, height: height).ToAbsoluteUrl(RunningContext, Request.PathBase);
                }
                else
                {
                    Src = FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase);
                }
                SrcOriginal = FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase);
            }
            else
            {
                Src = FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);

            PrepareNullImageFallback(value);
        }

        /// <summary>
        /// 图片加载失败时（文件已丢失、缩略图生成失败、存储或权限受限等），使用空图替代
        /// </summary>
        /// <param name="value"></param>
        private void PrepareNullImageFallback(HtmlAttributes value)
        {
            if (IsDesigningControl
                || NullImageType == NullImageType.None
                || String.IsNullOrEmpty(Src)
                || (isImage.HasValue && !isImage.Value)) // 非图片文件走图标分支，不挂载本事件
            {
                return;
            }

            JavascriptBuilder js = new JavascriptBuilder("this.onerror=null;this.src=")
                .String(CreateNullImageUrl());
            value.Add(ATTRIBUTE_ONERROR, js.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderBeginTag(HtmlWriter writer)
        {
            if (isImage.HasValue && !isImage.Value)
            {
                // 非空非图片
                writer.AddAttribute("xmlns", "http://www.w3.org/2000/svg");
                writer.AddStyleAttribute("text-anchor", "middle");
                writer.AddStyleAttribute("user-select", "none");
                writer.AddAttribute("viewBox", "0 0 32 32");
                writer.AddAttribute("fill", "none");
                writer.AddAttribute("stroke", "currentcolor");
                writer.AddAttribute("stroke-linecap", "round");
                writer.AddAttribute("stroke-linejoin", "round");
                writer.AddAttribute("stroke-width", "2");
                writer.RenderBeginTag("svg");
                return;
            }

            base.RenderBeginTag(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (isImage.HasValue && !isImage.Value)
            {
                // 非空非图片
                writer.Write(@"<path d=""M6 2 L6 30 26 30 26 10 18 2 Z M18 2 L18 10 26 10""></path>");
                return;
            }

            base.RenderChildren(writer);
        }
    }
}
