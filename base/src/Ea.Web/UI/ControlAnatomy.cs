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
using Ea.Web.Data.Field;
using Ea.Web.Operational;
using Ea.Web.Properties;
using Ea.Web.Script;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件剖析
    /// </summary>
    [GuidAttribute("ded57403-8027-4823-9d3d-2d80f61f4024")] //0374d5de278023489d3d2d80f61f4024
    public sealed class ControlAnatomy
    {
        private static readonly Type PageControlType = typeof (AbstractPageControl);

        private readonly Type type;
        private readonly Comb id;
        private readonly XmlClass xmlClass;
        private readonly bool isPageControl;
        private readonly TagNameType tagNameType;
        private readonly Dictionary<string, Type> propertyInterfaces = new Dictionary<string, Type>();
        private readonly bool hasRequiredInterfaces;
        private readonly IList<string> tags;
        private readonly Dictionary<string, ControlChildrenPropertyAnatomy> childrenProperties;
        private readonly bool hasChild;
        private readonly bool onlyRoot;
        private readonly IList<ControlTypeDescription> parentTypes;
        private readonly IList<ControlTypeDescription> childTypes;
        private readonly Dictionary<string, ControlValuePropertyAnatomy> valueProperties;

        private readonly DataResourceRequirement dataResourceRequirement;
        private readonly IList<DataControlDescriptionAttribute> dataControlUsages;
        private readonly ScriptAttribute script;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        internal ControlAnatomy(Kernel kernel, XmlClass xmlClass)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(xmlClass);
#endif

            this.xmlClass = xmlClass;
            type = xmlClass.Type;
            id = xmlClass.Id;

            isPageControl = PageControlType.IsAssignableFrom(type);

            // 声明Html标签
            object[] htmlTagAttrs = type.GetCustomAttributes(typeof(HtmlTagAttribute), true);
            if (htmlTagAttrs.Length > 0)
            {
                HtmlTagAttribute htmlTagAttr = (HtmlTagAttribute)htmlTagAttrs[0];
                tagNameType = new TagNameType(htmlTagAttr.TagName ?? htmlTagAttr.TagKey.ToString().ToLower(), htmlTagAttr.Type);
            }

            // 控件分类
            tags = new List<string>();
            foreach (ControlTagAttribute controlTagAttr in type.GetCustomAttributes(typeof (ControlTagAttribute), true))
            {
                tags.Add(controlTagAttr.ToString());
            }
            tags = ((List<string>) tags).AsReadOnly();

            // 分析常用控件接口及属性名
            // 是否存在必填接口
            hasRequiredInterfaces = typeof(IRequiredControlInterface).IsAssignableFrom(type);

            // 表控件
            if (typeof(IEntityControl).IsAssignableFrom(type))
            {
                // 字段控件
                if (typeof(IBfieldControl).IsAssignableFrom(type))
                {
                    if (typeof(IEdataBfieldControl).IsAssignableFrom(type))
                    {
                        // 数据表字段控件
                        propertyInterfaces.Add(nameof(IEdataBfieldControl.BfieldName), typeof(IEdataBfieldControl));
                    }
                    else
                    {
                        // 字段控件
                        propertyInterfaces.Add(nameof(IBfieldControl.BfieldName), typeof(IBfieldControl));
                    }
                }
                else
                {
                    propertyInterfaces.Add(nameof(IEntityControl.EntityName), typeof(IEntityControl));
                }
            }
            // 操作控件
            if (typeof(IOperationControl).IsAssignableFrom(type))
            {
                if (typeof(IBentityOperationControl).IsAssignableFrom(type))
                {
                    propertyInterfaces.Add(nameof(IBentityOperationControl.OperationId), typeof(IBentityOperationControl));
                }
                else
                {
                    propertyInterfaces.Add(nameof(IOperationControl.OperationId), typeof(IOperationControl));
                }
            }

            // 链接目标控件
            if (typeof(IResponderKeyControl).IsAssignableFrom(type))
            {
                propertyInterfaces.Add(nameof(IResponderKeyControl.ResponderKey), typeof(IResponderKeyControl));
            }

            // 特殊声明上级控件
            object[] parentAttrs = type.GetCustomAttributes(typeof (SpecialParentAttribute), true);
            if (parentAttrs.Length > 0)
            {
                parentTypes = new List<ControlTypeDescription>();
                foreach (SpecialParentAttribute attr in parentAttrs)
                {
                    if (attr.Type == null)
                    {
                        onlyRoot = true;
                        break;
                    }
                    parentTypes.Add(new ControlTypeDescription(attr.Type, attr.Inherited));
                }
            }

            object[] childrenAttrs = FindChildrenAttrs(type);
            if (childrenAttrs.Length > 0)
            {
                childTypes = new List<ControlTypeDescription>();
                foreach (ChildrenAttribute attr in childrenAttrs)
                {
                    if (attr.Type == null)
                    {
                        hasChild = true;
                        childTypes = null;
                        break;
                    }
                    childTypes.Add(new ControlTypeDescription(attr.Type, attr.Inherited));
                }
                if (childTypes != null)
                {
                    childTypes = ((List<ControlTypeDescription>) childTypes).AsReadOnly();
                }
            }
            else
            {
                IEnumerator<XmlEnumerableProperty> enumerablePropertyEnumerator = xmlClass.Properties.GetEnumerableEnumerator();
                enumerablePropertyEnumerator.Reset();
                while (enumerablePropertyEnumerator.MoveNext())
                {
                    XmlEnumerableProperty property = enumerablePropertyEnumerator.Current;
#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif
                    if (property.DataType != typeof (ControlCollection) || property.Name == nameof(Control.Controls))
                    {
                        continue;
                    }

                    if (childrenProperties == null)
                    {
                        childrenProperties = new Dictionary<string, ControlChildrenPropertyAnatomy>();
                    }
                    ControlChildrenPropertyAnatomy ccpa = new ControlChildrenPropertyAnatomy(this, property);
                    childrenProperties.Add(property.Name, ccpa);
                    if (ccpa.IsDefault)
                    {
                        DefaultChildrenPropertyAnatomy = ccpa;
                    }
                }
            }

            // 这里特别增加对页面型控件的自定义布局的特殊判断
            hasChild = hasChild || childTypes != null || childrenProperties != null || isPageControl;

            valueProperties = new Dictionary<string, ControlValuePropertyAnatomy>();
            foreach (XmlProperty xmlProperty in xmlClass.Properties)
            {
                if (xmlProperty.DataType == typeof (ControlCollection))
                {
                    continue;
                }
                if (xmlProperty.PropertyInfo.GetCustomAttributes(typeof(PropertyDesignerIgnoreAttribute), false).Length > 0)
                {
                    continue;
                }
                valueProperties.Add(xmlProperty.Name, new ControlValuePropertyAnatomy(this, xmlProperty));
            }

            // 控件数据资源需求
            dataResourceRequirement = ParseDataResourceRequirement(xmlClass);

            // 数据控件目标
            dataControlUsages = ParseDataControlUsages(xmlClass);

            // 脚本
            script = Util.GetSingleAttribute<ScriptAttribute>(type, true);

            // 样式
            Css = Util.GetSingleAttribute<CssAttribute>(type, true);
        }

        #region 分析控件的数据资源需求

        /// <summary>
        /// 分析控件的数据资源需求
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        private static DataResourceRequirement ParseDataResourceRequirement(XmlClass xmlClass)
        {
            DataResourceRequirement requirement = new DataResourceRequirement();

            foreach (DataItemResourceRequirementAttribute attr in xmlClass.Type.GetCustomAttributes(typeof (DataItemResourceRequirementAttribute), true))
            {
                requirement.Add(attr.Multi, attr.Type, attr.Name, attr.ItemKey);
            }

            foreach (DataNamedItemResourceRequirementAttribute attr in xmlClass.Type.GetCustomAttributes(typeof (DataNamedItemResourceRequirementAttribute), true))
            {
                requirement.Add(attr.Multi, attr.Type, attr.Name, attr.ItemKey);
            }

            return requirement;
        }

        #endregion

        #region 分析数据控件目标

        /// <summary>
        /// 分析数据控件目标
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        private static IList<DataControlDescriptionAttribute> ParseDataControlUsages(XmlClass xmlClass)
        {
            List<DataControlDescriptionAttribute> descriptions = new List<DataControlDescriptionAttribute>();
            foreach (DataControlDescriptionAttribute description in xmlClass.Type.GetCustomAttributes(typeof (DataControlDescriptionAttribute), false))
            {
                descriptions.Add(description);
            }
            return descriptions.AsReadOnly();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public XmlClass XmlClass
        {
            get { return xmlClass; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Resource.GetString(type) ?? type.Name;
        }

        /// <summary>
        /// 标签名称
        /// </summary>
        public TagNameType TagNameType
        {
            get { return tagNameType; }
        }

        /// <summary>
        /// 控件类型
        /// </summary>
        public IList<string> Tags
        {
            get { return tags; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsPageControl
        {
            get { return isPageControl; }
        }

        #region 父控件属性及方法

        /// <summary>
        /// 
        /// </summary>
        public bool HasSpecialParent
        {
            get { return parentTypes != null || onlyRoot; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<ControlTypeDescription> ParentTypes
        {
            get { return parentTypes; }
        }

        #endregion

        #region 子控件属性及方法

        /// <summary>
        /// 
        /// </summary>
        public bool HasChild
        {
            get { return hasChild; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<ControlTypeDescription> ChildTypes
        {
            get { return childTypes; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasSpecialChild
        {
            get
            {
                if (!hasChild)
                {
                    return false;
                }

                return childTypes != null;
            }
        }

        #endregion

        /// <summary>
        /// 数据资源要求
        /// </summary>
        public DataResourceRequirement DataResourceRequirement
        {
            get { return dataResourceRequirement; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="childType"></param>
        /// <returns></returns>
        internal bool IsMatch(Kernel kernel, Type childType)
        {
            if (childTypes != null)
            {
                foreach (ControlTypeDescription ctd in childTypes)
                {
                    if (ctd.IsMatch(childType))
                    {
                        return true;
                    }
                }
                return false;
            }
            else if (DefaultChildrenPropertyAnatomy != null)
            {
                // 只匹配默认子容器
                return DefaultChildrenPropertyAnatomy.IsMatch(kernel, childType);
            }
            return !GetPool(kernel).Get(childType).HasSpecialParent;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasChildrenProperty
        {
            get { return childrenProperties != null; }
        }

        /// <summary>
        /// 默认子控件容器
        /// </summary>
        public ControlChildrenPropertyAnatomy DefaultChildrenPropertyAnatomy
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public ControlChildrenPropertyAnatomy GetChildrenProperty(string name)
        {
            return childrenProperties[name];
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<ControlChildrenPropertyAnatomy> ChildrenProperties
        {
            get { return childrenProperties == null ? null : childrenProperties.Values; }
        }

        /// <summary>
        /// 数据控件用途
        /// </summary>
        public IList<DataControlDescriptionAttribute> DataControlUsages
        {
            get { return dataControlUsages; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public Control Create(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            Control control = kernel.CreateInstance<Control>(type);
            control.DesignId = Comb.NewComb();
            return control;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public ControlValuePropertyAnatomy GetValueProperty(string name)
        {
            return valueProperties[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="controlValuePropertyAnatomy"></param>
        /// <returns></returns>
        public bool TryGetValueProperty(string name, out ControlValuePropertyAnatomy controlValuePropertyAnatomy)
        {
            return valueProperties.TryGetValue(name, out controlValuePropertyAnatomy);
        }

        /// <summary>
        /// 值属性集合
        /// </summary>
        public ICollection<ControlValuePropertyAnatomy> ValueProperties
        {
            get { return valueProperties.Values; }
        }

        /// <summary>
        /// 是否存在必填接口
        /// </summary>
        public bool HasRequiredInterfaces
        {
            get { return hasRequiredInterfaces; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="interfaceType"></param>
        /// <returns></returns>
        internal bool TryGetPropertyInterface(string name, out Type interfaceType)
        {
            return propertyInterfaces.TryGetValue(name, out interfaceType);
        }

        /// <summary>
        /// 获取全部必填接口属性
        /// </summary>
        /// <returns></returns>
        public List<Type> GetAllRequiredInterfaces()
        {
            List<Type> types = new List<Type>();
            foreach(Type type in propertyInterfaces.Values)
            {
                if (typeof(IRequiredControlInterface).IsAssignableFrom(type))
                {
                    types.Add(type);
                }
            }
            return types;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public string GetPropertyDisplayName(Kernel kernel, string propertyName)
        {
            ArgumentValidation.CheckNull(nameof(propertyName), propertyName);
            string displayName = kernel.Resource.GetPropertyString(type, propertyName);
            return displayName ?? propertyName;
        }

        /// <summary>
        /// 脚本特征
        /// </summary>
        public ScriptAttribute Script
        {
            get => script;
        }

        /// <summary>
        /// 样式特征
        /// </summary>
        public CssAttribute Css
        {
            get;
            private set;
        }

        /// <summary>
        /// 清空控件的所有子控件
        /// </summary>
        /// <param name="control"></param>
        public void ClearChildren(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            if (control.GetType() != type)
            {
                throw new ArgumentException();
            }

            if (!hasChild)
            {
                return;
            }

            if (childrenProperties == null)
            {
                control.Controls.Clear();
            }
            else
            {
                foreach (ControlChildrenPropertyAnatomy childrenProperty in childrenProperties.Values)
                {
                    ((ControlCollection) childrenProperty.Property.GetValue(control)).Clear();
                }
            }
        }

        /// <summary>
        /// 获取控件的所有子控件
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public List<Control> GetChildren(Control control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            if (control.GetType() != type)
            {
                throw new ArgumentException();
            }

            List<Control> results = new List<Control>();

            if (!hasChild)
            {
                return results;
            }

            if (childrenProperties == null)
            {
                results.AddRange(control.Controls);
            }
            else
            {
                foreach (ControlChildrenPropertyAnatomy childrenProperty in childrenProperties.Values)
                {
                    results.AddRange((ControlCollection) childrenProperty.Property.GetValue(control));
                }
            }

            return results;
        }

        /// <summary>
        /// 处理控件中的引用
        /// </summary>
        /// <param name="instance"></param>
        /// <param name="old2new"></param>
        internal void ProcessRef(Control instance, IDictionary<Comb, Comb> old2new)
        {
            foreach(ControlValuePropertyAnatomy cvpa in ValueProperties)
            {
                if (cvpa.XmlProperty.DataType == typeof(Comb) && cvpa.DesignerDataType2 != null && cvpa.DesignerDataType2 == typeof(IDesignIdControl))
                {
                    Comb value = (Comb)cvpa.XmlProperty.GetValue(instance);
                    if (!value.IsEmpty && old2new.TryGetValue(value, out Comb newValue))
                    {
                        cvpa.XmlProperty.SetValue(instance, newValue);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ControlAnatomyPool GetPool(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<ControlAnatomyPool>(delegate { return new ControlAnatomyPool(kernel); });
        }

        #region 静态工具方法 - 获取指定控件的可设计父控件

        /// <summary>
        /// 获取指定控件的可设计父控件
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static Control GetDesignableParent(Control control)
        {
            Control parent = NullSafeGetDesignableParent(control);
            if (parent == null)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Web_UI_ControlAnatomy_NotFoundDesignableParent, control.GetType(), control.DesignId));
            }
            return parent;
        }

        /// <summary>
        /// 获取指定控件的可设计父控件
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static Control NullSafeGetDesignableParent(Control control)
        {
            ArgumentValidation.CheckNull("control", control);

            Control parent = control;
            while ((parent = parent.Parent) != null)
            {
                if (parent.IsDesignable)
                {
                    return parent;
                }
            }
            return null;
        }

        #endregion

        #region 静态工具方法 - 创建或初始化

        /// <summary>
        /// 创建设计时控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static T Create<T>(IRunningContext runningContext) where T : Control
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);

            ControlAnatomy ca = GetPool(runningContext.Kernel).Get(typeof (T));
            T control = (T) ca.Create(runningContext.Kernel);

            return control;
        }

        /// <summary>
        /// 创建控件，加入指定容器，并进行标准初始化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        public static T CreateInitialized<T>(IRunningContext runningContext, ControlCollection container) where T : Control
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("container", container);

            ControlAnatomy ca = GetPool(runningContext.Kernel).Get(typeof (T));
            T control = (T) ca.Create(runningContext.Kernel);
            container.Add(control);

            ControlFactoryManager factoryManager = ControlFactoryManager.GetInstance(runningContext.Kernel);
            ControlCreationOptions creationOptions = factoryManager.BuildCreationOptions(runningContext, container.Owner, null);
            factoryManager.Initialize(runningContext, creationOptions, control);

            return control;
        }

        #endregion

        #region 静态工具方法 - 尝试创建字段控件

        /// <summary>
        /// 比较控件与字段是否匹配
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controlCreationOptions"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        public static bool IsMatch(IRunningContext runningContext, ControlCreationOptions controlCreationOptions, Control control)
        {
            Kernel kernel = runningContext.Kernel;

            Bfield bfield = controlCreationOptions.Bfield;
            if (bfield == null)
            {
                return false;
            }

            ControlAnatomy ca = GetPool(kernel).Get(control.GetType());
            foreach(DataControlDescriptionAttribute attr in ca.DataControlUsages)
            {
                if (attr.BfieldType.IsAssignableFrom(bfield.GetType()))
                {
                    if (attr.FilterType != null)
                    {
                        IDataControlFilter filter = kernel.CreateInstance<IDataControlFilter>(attr.FilterType);
                        if (filter.IsMatch(runningContext, controlCreationOptions))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        return true;
                    }
                }
            }

            // 特殊判断非数据绑定型控件
            if (ca.DataControlUsages.Count == 0)
            {
                return control is IBfieldControl;
            }

            return false;
        }

        /// <summary>
        /// 尝试创建字段控件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <param name="targetss"></param>
        /// <returns></returns>
        public static ICollection<Type> GetAllBfieldControlType(IRunningContext runningContext, ControlCreationOptions creationOptions, params DataControlTargets[] targetss)
        {
            List<Type> results = new List<Type>();
            ICollection<Duality<ControlAnatomy, DataControlDescriptionAttribute>> candidates = FindAllBfieldControlType(runningContext, creationOptions, targetss);
            foreach (Duality<ControlAnatomy, DataControlDescriptionAttribute> candidate in candidates)
            {
                if (!results.Contains(candidate.One.Type))
                {
                    results.Add(candidate.One.Type);
                }
            }
            return results;
        }

        /// <summary>
        /// 尝试创建字段控件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <param name="control"></param>
        /// <param name="targetss"></param>
        /// <returns></returns>
        public static bool TryCreateBfield(IRunningContext runningContext, ControlCreationOptions creationOptions, out Control control, params DataControlTargets[] targetss)
        {
            Kernel kernel = runningContext.Kernel;

            ICollection<Duality<ControlAnatomy, DataControlDescriptionAttribute>> candidates = FindAllBfieldControlType(runningContext, creationOptions, targetss);
            if (candidates.Count > 0)
            {
                ControlFactoryManager factoryManager = ControlFactoryManager.GetInstance(kernel);
                foreach (Duality<ControlAnatomy, DataControlDescriptionAttribute> candidate in candidates)
                {
                    Control candidateInstance = candidate.One.Create(kernel);
                    factoryManager.Initialize(runningContext, creationOptions, candidateInstance);
                    if (candidateInstance.InternalValidate(runningContext, false))
                    {
                        control = candidateInstance;
                        return true;
                    }
                }
            }

            control = null;
            return false;
        }

        #region 查找所有符合条件的控件类型

        /// <summary>
        /// 查找所有符合条件的控件类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <param name="targetss"></param>
        /// <returns></returns>
        private static ICollection<Duality<ControlAnatomy, DataControlDescriptionAttribute>> FindAllBfieldControlType(IRunningContext runningContext, ControlCreationOptions creationOptions, params DataControlTargets[] targetss)
        {
            Kernel kernel = runningContext.Kernel;
            ControlAnatomyPool pool = GetPool(kernel);
            ControlAnatomy parentAnatomy = null;
            if (creationOptions.Target != null)
            {
                parentAnatomy = pool.Get(creationOptions.Target.GetType());
            }

            List<Duality<ControlAnatomy, DataControlDescriptionAttribute>> results = new List<Duality<ControlAnatomy, DataControlDescriptionAttribute>>();
            HashSet<Type> hashset = new HashSet<Type>();
            foreach (DataControlTargets targets in targetss)
            {
                List<Duality<ControlAnatomy, DataControlDescriptionAttribute>> candidates = new List<Duality<ControlAnatomy, DataControlDescriptionAttribute>>();
                foreach (ControlAnatomy ca in pool)
                {
                    if (parentAnatomy != null && !parentAnatomy.IsMatch(kernel, ca.Type))
                    {
                        continue;
                    }

                    DataControlDescriptionAttribute attr = ca.Match(creationOptions, targets);
                    if (attr != null && typeof(IBfieldControl).IsAssignableFrom(ca.Type))
                    {
                        if (attr.FilterType == null || kernel.CreateInstance<IDataControlFilter>(attr.FilterType).IsMatch(runningContext, creationOptions))
                        {
                            candidates.Add(new Duality<ControlAnatomy, DataControlDescriptionAttribute>(ca, attr));
                        }
                    }
                }

                // 找不到匹配的控件
                if (candidates.Count == 0)
                {
                    continue;
                }

                // 从匹配控件中找出最优匹配
                if (candidates.Count > 1)
                {
                    Sort(candidates);
                }
                ControlFactoryManager factoryManager = ControlFactoryManager.GetInstance(kernel);
                foreach (Duality<ControlAnatomy, DataControlDescriptionAttribute> candidate in candidates)
                {
                    if (!hashset.Contains(candidate.One.Type))
                    {
                        results.Add(candidate);
                        hashset.Add(candidate.One.Type);
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="candidates"></param>
        /// <returns></returns>
        private static void Sort(List<Duality<ControlAnatomy, DataControlDescriptionAttribute>> candidates)
        {
            candidates.Sort(delegate(Duality<ControlAnatomy, DataControlDescriptionAttribute> d1, Duality<ControlAnatomy, DataControlDescriptionAttribute> d2)
                                     {
                                         if (d1.Two.BfieldType != d2.Two.BfieldType)
                                         {
                                             // 基类的优先级小于派生类
                                             if (d1.Two.BfieldType.IsAssignableFrom(d2.Two.BfieldType))
                                             {
                                                 // d1 为 d2 的基类
                                                 return 1;
                                             }
                                             if (d2.Two.BfieldType.IsAssignableFrom(d1.Two.BfieldType))
                                             {
                                                 // d2 为 d1 的基类
                                                 return -1;
                                             }
                                         }

                                         if (d1.Two.IsDefault)
                                         {
                                             return d2.Two.IsDefault ? string.CompareOrdinal(d1.One.Type.FullName, d2.One.Type.FullName) : -1;
                                         }
                                         return d2.Two.IsDefault ? 1 : string.CompareOrdinal(d1.One.Type.FullName, d2.One.Type.FullName);
                                     });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="creationOptions"></param>
        /// <param name="targets"></param>
        /// <returns></returns>
        private DataControlDescriptionAttribute Match(ControlCreationOptions creationOptions, DataControlTargets targets)
        {
            if (creationOptions.Bfield == null)
            {
                return null;
            }

            foreach (DataControlDescriptionAttribute attr in DataControlUsages)
            {
                if ((targets & attr.Targets) == 0)
                {
                    continue;
                }

                if (attr.BfieldType != null)
                {
                    if (!attr.BfieldType.IsInstanceOfType(creationOptions.Bfield))
                    {
                        continue;
                    }
                }

                return attr;
            }

            return null;
        }

        #endregion

        #endregion

        #region 内部工具方法

        /// <summary>
        /// 根据继承链逐级向基类查找特征
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static object[] FindChildrenAttrs(Type type)
        {
            object[] attrs = type.GetCustomAttributes(typeof(ChildrenAttribute), false);
            if (attrs.Length > 0)
            {
                return attrs;
            }

            if (type.GetCustomAttributes(typeof(ChildfreeAttribute), false).Length > 0)
            {
                return Array.Empty<object>();
            }

            Type baseType = type.BaseType;
            if (baseType == null || baseType == typeof(Control))
            {
                return Array.Empty<object>();
            }
            return FindChildrenAttrs(baseType);
        }

        #endregion
    }
}