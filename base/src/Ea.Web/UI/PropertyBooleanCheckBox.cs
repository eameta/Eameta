using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyBooleanCheckBox<TData> : HtmlInputBooleanCheckBox, IDataControl
    {
        bool initialValueAssigned;

        /// <summary>
        /// 
        /// </summary>
        public PropertyBooleanCheckBox()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyBooleanCheckBox(string propertyName)
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyBooleanCheckBox<TData> SetDataName(string value)
        {
            DataName = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool InitialChecked
        {
            get
            {
                EnsureInitialValue();
                return base.InitialChecked;
            }
            set { base.InitialChecked = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureInitialValue()
        {
            if (initialValueAssigned)
            {
                return;
            }

            // 初始化中时，需要的数据不一定存在
            if (DataContextIsInitializing)
            {
                if (!DataContext.Contains<TData>(DataName))
                {
                    return;
                }
            }

            TData target = DataContext.Get<TData>(DataName);
            InitialChecked = Eval.Do<bool>(Kernel, target, PropertyName);
            initialValueAssigned = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData target = DataContext.Get<TData>(DataName);
            if (TryGetPost(out bool isChecked))
            {
                Eval.SetProperty(Kernel, target, PropertyName, isChecked);
            }
            else
            {
                Eval.SetProperty(Kernel, target, PropertyName, false);
            }
        }

        #region 创建普通Checkbox框

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="dataName"></param>
        /// <param name="inline"></param>
        /// <param name="hasLabel"></param>
        /// <returns></returns>
        public static HtmlDiv CreateNormal(string propertyName, string dataName, bool inline, bool hasLabel)
        {
            return CreateAny(propertyName, dataName, false, inline, hasLabel);
        }

        #endregion

        #region 创建Switch开关

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        [Obsolete]
        public static HtmlDiv CreateSwitch(string propertyName, bool inline)
        {
            return CreateSwitch(propertyName, String.Empty, inline, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="dataName"></param>
        /// <param name="inline"></param>
        /// <param name="hasLabel"></param>
        /// <returns></returns>
        [Obsolete]
        public static HtmlDiv CreateSwitch(string propertyName, string dataName, bool inline, bool hasLabel)
        {
            return CreateAny(propertyName, dataName, true, inline, hasLabel);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="dataName"></param>
        /// <param name="asSwitch"></param>
        /// <param name="inline"></param>
        /// <param name="hasLabel"></param>
        /// <returns></returns>
        private static HtmlDiv CreateAny(string propertyName, string dataName, bool asSwitch, bool inline, bool hasLabel)
        {
            HtmlDiv checkLabel = new HtmlDiv();

            PropertyBooleanCheckBox<TData> checkbox = new PropertyBooleanCheckBox<TData>(propertyName);
            checkLabel.Controls.Add(checkbox);
            checkbox.DataName = dataName;
            checkbox.DefaultCssNameEnable = false;

            HtmlLabel label = new HtmlLabel();
            label.ForControl = checkbox;
            if (hasLabel)
            {
                label.AddDataBinding(delegate (DataContext dataContext, Control control)
                {
                    control.As<HtmlLabel>().SetContent(control.GetPropertyString<TData>(propertyName));
                });
            }
            checkLabel.Controls.Add(label);

            SetUsualCss(checkLabel, checkbox, label, asSwitch, inline);

            return checkLabel;
        }

    }
}
