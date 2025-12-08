using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Mold;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 栅格分栏
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bdd77403-4d90-4d3e-9937-fa218c460a52")] //0374d7bd904d3e4d9937fa218c460a52
    public class RepeaterGridColumnarRenderer : RepeaterRenderer
    {
        private int columnCount = 2;
        private bool isFluid = true;

        /// <summary>
        /// 分栏数
        /// </summary>
        public int ColumnCount
        {
            get { return columnCount; }
            set { columnCount = Math.Max(2, value); }
        }

        /// <summary>
        /// 采用流式栅格
        /// </summary>
        public bool IsFluid
        {
            get { return isFluid; }
            set { isFluid = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repeater"></param>
        /// <param name="writer"></param>
        protected override void Render(Repeater repeater, HtmlWriter writer)
        {
            int colspan = 12/ColumnCount;
            List<Control>[] columns = new List<Control>[ColumnCount];
            for(int i = 0; i < ColumnCount; i++)
            {
                columns[i] = new List<Control>();
            }
            int columnIndex = -1;
            foreach (Control child in repeater.Controls)
            {
                columnIndex++;
                if (columnIndex >= ColumnCount)
                {
                    columnIndex = 0;
                }
                columns[columnIndex].Add(child);
            }

            //
            writer.AddAttribute(HtmlAttribute.Class, "d-flex flex-wrap");
            writer.RenderBeginTag(HtmlTag.Div);
            foreach(List<Control> column in columns)
            {
                writer.AddAttribute(HtmlAttribute.Class, "p-3");
                writer.AddAttribute(HtmlAttribute.Style, "width:" + (1d/ColumnCount).ToString("#.######%"));
                writer.RenderBeginTag(HtmlTag.Div);

                foreach(Control columnChild in column)
                {
                    columnChild.RenderControl(writer);
                }

                writer.RenderEndTag();
            }
            writer.RenderEndTag();
        }
    }
}
