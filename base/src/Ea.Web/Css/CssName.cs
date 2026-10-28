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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e3d57403-fc3e-4de4-b362-db34c5dc49d5")] //0374d5e33efce44db362db34c5dc49d5
    public sealed class CssName: IXmlIgnoreDynamic
    {
        private CssNameItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        public CssNameItemCollection Items
        {
            get { return items ??= new CssNameItemCollection(); }
        }

        /// <summary>
        /// 加入直接样式
        /// </summary>
        /// <param name="className"></param>
        public CssName Add(string className)
        {
            ArgumentValidation.CheckNull(nameof(className), className);
            AddString(className);
            return this;
        }

        /// <summary>
        /// 加入内嵌样式（采用枚举方式）
        /// </summary>
        /// <param name="className"></param>
        public CssName Add(object className)
        {
            ArgumentValidation.CheckNull(nameof(className), className);

            if (className.GetType().IsEnum)
            {
                AddEnum(className);
            }
            else if (className is string)
            {
                AddString((string)className);
            }
            else if (className is Comb)
            {
                AddComb((Comb)className);
            }
            else
            {
                Items.Add((CssNameItem)className);
            }

            return this;
        }

        /// <summary>
        /// 加入元数据型样式
        /// </summary>
        /// <param name="className"></param>
        public void Add(Comb className)
        {
            ArgumentValidation.CheckEmpty(nameof(className), className);
            AddComb(className);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public CssName Add(params object[] classNames)
        {
            foreach (object className in classNames)
            {
                if (className == null)
                {
                    throw new ArgumentNullException();
                }
                AddImpl(className);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public CssName Add(IEnumerable<object> classNames)
        {
            ArgumentValidation.CheckNull(nameof(classNames), classNames);

            foreach (object className in classNames)
            {
                if (className == null)
                {
                    throw new ArgumentNullException();
                }
                AddImpl(className);
            }
            return this;
        }

        #region 工具方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        private void AddImpl(object className)
        {
            Items.Add(CreateCssNameItem(className));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        private CssNameItem CreateCssNameItem(object className)
        {
            if (className is string)
            {
                return new CssNamePlainItem((string)className);
            }
            else if (className is Comb)
            {
                return new CssNameMetaItem((Comb)className);
            }
            else if (className.GetType().IsEnum)
            {
                return new CssNameEnumItem(className);
            }
            else if (className is CssName)
            {
                return new CssNameCssNameItem((CssName)className);
            }
            else if (className is CssNameItem)
            {
                return (CssNameItem)className;
            }
            else
            {
                throw new NotSupportedException(string.Format("className's type \"{0}\" is not suppported.", className.GetType()));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        private void AddString(string className)
        {
            Items.Add(new CssNamePlainItem(className));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        private void AddEnum(object className)
        {
            Items.Add(new CssNameEnumItem(className));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clssName"></param>
        private void AddComb(Comb clssName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssName"></param>
        private void AddCssName(CssName cssName)
        {
            Items.Add(new CssNameCssNameItem(cssName));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        public string Execute(IRunningContext runningContext, Control control)
        {
            return items?.Execute(runningContext, control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty()
        {
            return items == null || items.Count == 0;
        }

        #region 转换为简单项集合（便于设计）

        /// <summary>
        /// 转换为简单项集合（便于设计）
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CssNameItem> ToPlainItems()
        {
            List<CssNameItem> items = new List<CssNameItem>(Items.Count);
            AddPlainItemsTo(items, this);
            return items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="results"></param>
        /// <param name="cssName"></param>
        private static void AddPlainItemsTo(List<CssNameItem> results, CssName cssName)
        {
            foreach (CssNameItem item in cssName.Items)
            {
                if (item is CssNameCssNameItem cssNameCssNameItem)
                {
                    AddPlainItemsTo(results, cssNameCssNameItem.Value);
                }
                else
                {
                    results.Add(item);
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        /// <returns></returns>
        public bool Contains(object className)
        {
            return Items.Contains(CreateCssNameItem(className));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        public void Remove(params object[] classNames)
        {
            foreach(object className in classNames)
            {
                Items.Remove(CreateCssNameItem(className));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            items?.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesignPrompt(IRunningContext runningContext)
        {
            if (items == null || items.Count == 0)
            {
                return String.Empty;
            }

            StringBuilder builder = new StringBuilder();
            foreach(CssNameItem item in Items)
            {
                builder.Append(item.GetDesignPrompt(runningContext)).Append(Formatter.SPACE);
            }
            builder.Length -= Formatter.SPACE.Length;

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public static string ToString(IRunningContext runningContext, params object[] classNames)
        {
            if (classNames.Length == 0)
            {
                return String.Empty;
            }

            StringBuilder builder = new StringBuilder();
            foreach(object className in classNames)
            {
                builder.Append(ToString(runningContext, className)).Append(Formatter.SPACE);
            }
            builder.Length -= Formatter.SPACE.Length;
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="className"></param>
        /// <returns></returns>
        public static string ToString(IRunningContext runningContext, object className)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (className == null)
            {
                return null;
            }

            if (className.GetType().IsEnum)
            {
                EnumCssName enumCssName;
                if (EnumCssName.GetHelper(runningContext.Kernel).TryGetByValue(className, out enumCssName))
                {
                    return enumCssName.Name;
                }
            }
            else if (className is string)
            {
                return (string)className;
            }
            else if (className is Comb)
            {
                throw new NotImplementedException();
            }

            return null;
        }
    }
}
