using Ea.Data;
using Ea.Globalization;
using Ea.Meta;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 表单外观
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b2126d03-e5db-4586-b0b7-9c774eb7f4cd")] //036d12b2dbe58645b0b79c774eb7f4cd
    public sealed class BentityAppearanceSheet : SecondaryMetaModel
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private BentityAppearance parent;
        private BentityAppearanceSheetItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityAppearance Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceSheetItemCollection Items
        {
            get { return items ??= new BentityAppearanceSheetItemCollection(this); }
        }

        /// <summary>
        /// 表单项默认跨度
        /// </summary>
        public Grid12Colspan ItemDefaultColspan
        {
            get;
            set;
        }

        #region 初始化

        /// <summary>
        /// 初始化 - 自动补齐缺失的字段
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            // 补上自上次以来新增的字段
            bool isEmpty = Items.Count == 0;
            foreach (Bfield bfield in Parent.Bentity.Fields)
            {
                // 为空时，不判断上一次布局字段集合
                if ((Parent.LatestBfields.Contains(bfield.Name) && !isEmpty)
                    || Items.Contains(bfield)
                    || bfield is IdBfield)
                {
                    continue;
                }

                Items.Add(new BentityAppearanceSheetBfieldItem(bfield));
            }

            HashSet<Comb> removed = new HashSet<Comb>();
            foreach (BentityAppearanceSheetItem item in Items)
            {
                try
                {
                    item.InternalInitialize(runningContext);
                }
                catch(Exception ex)
                {
                    Logger.Warn($"Fail to initial {item.GetType().Name} ({MetaUtil.BuildKey(item)}).", ex);
                    removed.Add(item.Id);
                }
            }

            // 删除所有异常的项
            foreach (Comb itemId in removed)
            {
                Items.Remove(itemId);
            }
        }

        #endregion

        #region 元模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityAppearance.DefaultSheet));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public BentityAppearanceSheet Clone(Kernel kernel)
        {
            BentityAppearanceSheet clone = XmlUtil.Clone(kernel, this);
            clone.Items.Clear();

            foreach (BentityAppearanceSheetItem item in Items)
            {
                BentityAppearanceSheetItem itemClone = XmlUtil.Clone(kernel, item);
                itemClone.Id = Comb.NewComb();
                clone.Items.Add(itemClone);
            }

            return clone;
        }
    }
}
