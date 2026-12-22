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

using Ea.Authorization;
using Ea.Globalization;
using Ea.Meta;
using Ea.Operational;
using Ea.Web.Data;
using Ea.Web.Data.Field;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件基类
    /// </summary>
    public class Control : SecondaryMetaModel, IDesignIdControl
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        #region 常量定义

        /// <summary>
        /// 
        /// </summary>
        public const string SYS_PARAM_MODAL_FLAG = "Modal.Flag";
        /// <summary>
        /// 
        /// </summary>
        public const char UNIQUE_ID_SPLITTER = '-';
        /// <summary>
        /// 
        /// </summary>
        public const char CLIENT_ID_SPLITTER = '_';
        /// <summary>
        /// 
        /// </summary>
        public const string CLIENT_ID_SPLITTER_STR = "_";

        /// <summary>
        /// 控件树最大层级（超过则认为控件树已异常，可能是循环引用）
        /// </summary>
        internal const int MAX_CONTROL_HIERARCHY_DEPTH = 256;

        /// <summary>
        /// 布局片段引用链最大层级（超过则认为引用链已异常，可能是循环引用）
        /// </summary>
        internal const int MAX_PRESENCE_REFERENCING_DEPTH = 32;

        #endregion

        private static readonly string[] UsualNames;

        private readonly bool isNamingContainer;
        private readonly ControlCollection controls;

        private Page page;
        private string cachedId;
        private string cachedUniqueId;
        private string cachedUniqueIdPrefix;
        private string cachedClientId;
        private Control namingContainer;
        private NamingControlCollection allocatedNamingControls;
        private Control parentControl;
        private int nameIndex;
        private ControlLifePeriod lifePeriod = ControlLifePeriod.Create;

        private bool childControlsCreated;
        private Expression visibleCondition;

        private readonly DataResourceCreatingType dataResourceCreatingType = DataResourceCreatingType.None;
        // 前置数据源
        private ControlDataSources preDataSources;
        // 后置数据源
        private ControlDataSources dataSources;
        private DataResource dataResource;
        private DataContext dataContext;
        private bool dataContextIsInitializing;
        private DataContext initializingDataContext;
        private Exception dataContextInitializingException; // 初始化期间发生的异常
        private Comb dataContextLocalTimestamp;
        // 防止死循环
        private bool dataContextIsCreating;
        // 锁定数据上下文，防止在错误的阶段使用。
        // 设计时全程锁定数据上下文，在运行时的前期阶段也锁定数据上下文，不允许使用。
        private bool dataContextLocked = true;
        // 是否已触发数据上下文的首次使用事件
        private bool dataContextFirstUsingInvoked;

        private ControlScriptManager script;
        // 控件设置信息，具有上下级继承关系
        private ControlOptionsCollection controlOptionsCollection;
        // 设计类
        private Comb designId;
        private string designTitle;
        private bool isDesigningControl;
        private bool isDesignable;
        private Presence declearingPresence;
        // 设计时避免查找Page而特别设定的运行上下文，或者在页面创建但未运行时使用
        protected IRunningContext designingRunningContext;
        protected int designingRunningContextCounter;

        private string nameInLog;

        #region 静态构造函数

        /// <summary>
        /// 
        /// </summary>
        static Control()
        {
            UsualNames = new string[]
                                 {
                                     "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
                                     "11", "12", "13", "14", "15", "16", "17", "18", "19", "20",
                                     "21", "22", "23", "24", "25", "26", "27", "28", "29", "30",
                                     "31", "32", "33", "34", "35", "36", "37", "38", "39", "40",
                                     "41", "42", "43", "44", "45", "46", "47", "48", "49", "50",
                                     "51", "52", "53", "54", "55", "56", "57", "58", "59", "60",
                                     "61", "62", "63", "64", "65", "66", "67", "68", "69", "70",
                                     "71", "72", "73", "74", "75", "76", "77", "78", "79", "80",
                                     "81", "82", "83", "84", "85", "86", "87", "88", "89", "90",
                                     "91", "92", "93", "94", "95", "96", "97", "98", "99", "100",
                                     "101", "102", "103", "104", "105", "106", "107", "108", "109", "110",
                                     "111", "112", "113", "114", "115", "116", "117", "118", "119", "120",
                                     "121", "122", "123", "124", "125", "126", "127", "128", "129", "130",
                                     "131", "132", "133", "134", "135", "136", "137", "138", "139", "140",
                                     "141", "142", "143", "144", "145", "146", "147", "148", "149", "150",
                                     "151", "152", "153", "154", "155", "156", "157", "158", "159", "160",
                                     "161", "162", "163", "164", "165", "166", "167", "168", "169", "170",
                                     "171", "172", "173", "174", "175", "176", "177", "178", "179", "180",
                                     "181", "182", "183", "184", "185", "186", "187", "188", "189", "190",
                                     "191", "192", "193", "194", "195", "196", "197", "198", "199", "200",
                                     "201", "202", "203", "204", "205", "206", "207", "208", "209", "210",
                                     "211", "212", "213", "214", "215", "216", "217", "218", "219", "220",
                                     "221", "222", "223", "224", "225", "226", "227", "228", "229", "230",
                                     "231", "232", "233", "234", "235", "236", "237", "238", "239", "240",
                                     "241", "242", "243", "244", "245", "246", "247", "248", "249", "250",
                                     "251", "252", "253", "254", "255"
                                 };
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public Control()
            : this(DataResourceCreatingType.None)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected Control(DataResourceCreatingType dataResourceCreatingType)
        {
            isNamingContainer = this is INamingContainer;
            controls = new ControlCollection(this);
            this.dataResourceCreatingType = dataResourceCreatingType;
        }

        /// <summary>
        /// 父控件
        /// </summary>
        [XmlIgnore]
        public Control Parent
        {
            get { return parentControl; }
            internal set
            {
                if (value != null)
                {
                    EnsureNoCircularInsert(value, this);
                }
                parentControl = value;
            }
        }

        /// <summary>
        /// 所属页面
        /// </summary>
        [XmlIgnore]
        internal Page Page
        {
            get
            {
                if (page == null)
                {
                    if (Parent != null)
                    {
                        page = Parent.Page;
                    }
                    else if (this is Page)
                    {
                        page = (Page) this;
                    }
                }
                return page;
            }
            set { page = value; }
        }

        /// <summary>
        /// 设置当前控件的所属Page给目标控件，用于控件设计时不加入控件树，但拥有所属页面的情况
        /// </summary>
        /// <param name="target"></param>
        public void SetPageTo(Control target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            target.Page = Page;
        }

        /// <summary>
        /// 确保获取所属页面，为空时抛出异常
        /// </summary>
        /// <returns></returns>
        private Page EnsurePage()
        {
            Page p = Page;
            if (p == null)
            {
                // 本异常应该从代码角度避免
                throw new CodeException(Formatter.String(Resources.Ex_Ea_Web_UI_Control_PageIsNull, GetType().Name));
            }
            return p;
        }

        /// <summary>
        /// 日志中使用的控件名字
        /// </summary>
        private string NameInLog
        {
            get { return nameInLog ??= (string.IsNullOrEmpty(UniqueId) ? GetType().Name: $"{GetType().Name}({UniqueId})"); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ControlExceptionManager ExceptionManager
        {
            get { return EnsurePage().InternalExceptionManager; }
        }

        /// <summary>
        /// 验证异常管理器
        /// </summary>
        [XmlIgnore]
        public ControlValidatingExceptionManager ValidatingExceptionManager
        {
            get { return EnsurePage().InternalValidatingExceptionManager; }
        }

        /// <summary>
        /// 页面是否为回发状态
        /// </summary>
        protected virtual bool IsPostBack
        {
            get { return EnsurePage().IsPostBack; }
        }

        /// <summary>
        /// 模态窗口标志
        /// </summary>
        protected bool ModalFlag
        {
            get { return EnsurePage().InternalModalFlag; }
        }

        /// <summary>
        /// 页面标题
        /// </summary>
        protected string PageTitle
        {
            get { return EnsurePage().Title; }
            set { EnsurePage().Title = value; }
        }

        /// <summary>
        /// 页面副标题
        /// </summary>
        protected string PageSubtitle
        {
            get { return EnsurePage().Subtitle; }
            set { EnsurePage().Subtitle = value; }
        }

        /// <summary>
        /// 控件当前所处的生命期阶段
        /// </summary>
        [XmlIgnore]
        public ControlLifePeriod LifePeriod
        {
            get { return lifePeriod; }
            private set { lifePeriod = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual Responder Responder
        {
            get
            {
                if (IsDesigningControl)
                {
                    return Parent == null ? null : Parent.Responder;
                }
                return EnsurePage().InternalResponder;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual ResponderExtension ResponderExtension
        {
            get => Responder.GetExtension(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool HasRunningContext()
        {
            return designingRunningContext != null || Page != null;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IRunningContext RunningContext
        {
            get
            {
                if (IsDesigningControl)
                {
                    return Parent == null ? (designingRunningContext ?? EnsurePage().InternalRunningContext) : Parent.RunningContext;
                }
                return designingRunningContext ?? EnsurePage().InternalRunningContext;
            }
        }

        /// <summary>
        /// 设置设计时运行上下文，仅设计时使用，一般对根控件调用本方法（因为控件的很多方法都是递归向上的）
        /// </summary>
        /// <param name="value"></param>
        public void SetDesiningRunningContext(IRunningContext value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            designingRunningContext = value;
            designingRunningContextCounter++;
        }

        /// <summary>
        /// 取消控件的设计时运行上下文设置
        /// </summary>
        /// <param name="invoker"></param>
        public void UnsetDesiningRunningContext(string invoker)
        {
            designingRunningContextCounter--;
            if (designingRunningContextCounter == 0)
            {
                designingRunningContext = null;
            }
        }

        /// <summary>
        /// 设置设计时运行上下文，执行动作，然后取消设计时上下文设置
        /// </summary>
        /// <param name="rc"></param>
        /// <param name="action"></param>
        public void WithDesiningRunningContext(IRunningContext rc, Action action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            SetDesiningRunningContext(rc);
            try
            {
                action();
            }
            finally
            {
                UnsetDesiningRunningContext(null);
            }
        }

        /// <summary>
        /// 数据岛
        /// </summary>
        public IDataIsland DataIsland
        {
            get { return EnsurePage().InternalDataIsland; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IDao GetDao()
        {
            return RunningContext.Actuator<IDao>();
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Kernel Kernel
        {
            get { return RunningContext.Kernel; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Service<T>()
        {
            return RunningContext.Service<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="command"></param>
        protected void Transact(string comment, ICommand command)
        {
            RunningContext.Transact(comment, command);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="commands"></param>
        protected void Transact(string comment, params ICommand[] commands)
        {
            RunningContext.Transact(comment, commands);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="handler"></param>
        protected void Transact(string comment, Action<ITransactionalRunningContext> handler)
        {
            RunningContext.Transact(comment, handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        protected T GetOperation<T>(Comb id) where T: Operation
        {
            return Service<IOperationService>().Get<T>(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected Bentity GetBentity(string entityName)
        {
            return Service<IBentityService>().Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        protected Bentity GetBentity(int entitySn)
        {
            return Service<IBentityService>().Get(Service<IEntityService>().Configurator.Get(entitySn).Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        protected Bfield GetBfield(string entityName, string bfieldName)
        {
            return Service<IBentityService>().Get(entityName).Get(bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected Entity GetEntity(string entityName)
        {
            return Service<IEntityService>().Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        protected Entity GetEntity(int entitySn)
        {
            return Service<IEntityService>().Configurator.Get(entitySn);
        }

        #region 资源帮助方法

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ResourceManager Resource
        {
            get { return Kernel.Resource; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetString<T>()
        {
            return Kernel.Resource.GetString(typeof (T)) ?? typeof(T).Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetString(Type type)
        {
            return Kernel.Resource.GetString(type) ?? type.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceString"></param>
        /// <returns></returns>
        public bool TryGetString(Type type, out string resourceString)
        {
            return (resourceString = Kernel.Resource.GetString(type)) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <returns></returns>
        public string GetString(string localName)
        {
            return Kernel.Resource.GetString(GetType(), localName) ?? localName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string GetString(object value)
        {
            return Kernel.Resource.GetString(value) ?? value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="localName"></param>
        /// <returns></returns>
        public string GetString(Type type, string localName)
        {
            return Kernel.Resource.GetString(type, localName) ?? localName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <returns></returns>
        public string GetString<T>(string localName)
        {
            return Kernel.Resource.GetString(typeof (T), localName) ?? localName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public string GetPropertyString(Type type, string propertyName)
        {
            return Kernel.Resource.GetPropertyString(type, propertyName) ?? propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public string GetPropertyString<T>(string propertyName)
        {
            return Kernel.Resource.GetPropertyString(typeof (T), propertyName) ?? propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        public string GetPropertyRes<T>(string propertyName, string resName)
        {
            return Kernel.Resource.GetPropertyRes(typeof(T), propertyName, resName) ?? resName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        public string GetPropertyRes(Type type, string propertyName, string resName)
        {
            return Kernel.Resource.GetPropertyRes(type, propertyName, resName) ?? resName;
        }

        #endregion

        #region 标识相关属性和方法

        /// <summary>
        /// 当前控件为命名容器
        /// </summary>
        [XmlIgnore]
        public bool IsNamingContainer
        {
            get { return isNamingContainer; }
        }

        /// <summary>
        /// 命名容器（即为当前控件命名的容器控件）
        /// </summary>
        private Control NamingContainer
        {
            get
            {
                if ((namingContainer == null) && (Parent != null))
                {
                    namingContainer = Parent.IsNamingContainer ? Parent : Parent.NamingContainer;
                }
                return namingContainer;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        private string AllocateNewName(Control control)
        {
            string name = nameIndex < UsualNames.Length ? UsualNames[nameIndex] : nameIndex.ToString(CultureInfo.InvariantCulture);
            nameIndex++;

            // 没有命名容器时，控件为顶级控件，应增加字母前缀，以符合javascript语法规则
            name = (NamingContainer == null) ? "c" + name : name;

            RegisterAllocatedNamingControl(name, control);
            return name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="control"></param>
        private void RegisterAllocatedNamingControl(string name, Control control)
        {
            EnsureAllocatedNamingControls();
            allocatedNamingControls.Add(name, control);
        }

        /// <summary>
        /// 控件本地标识（即由命名容器分配的标识）
        /// </summary>
        private string Id
        {
            get
            {
                EnsureId();
                return cachedId;
            }
        }

        /// <summary>
        /// 确保控件已分配本地标识（当控件加入）
        /// </summary>
        private void EnsureId()
        {
            if (cachedId != null)
            {
                return;
            }

            Control _namingContainer = NamingContainer;
            cachedId = _namingContainer == null ? string.Empty : _namingContainer.AllocateNewName(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetUniqueIdPrefix()
        {
            if (cachedUniqueIdPrefix != null)
            {
                return cachedUniqueIdPrefix;
            }

            string _uniqueId = UniqueId;
            if (_uniqueId == null)
            {
                cachedUniqueIdPrefix = string.Empty;
            }
            else
            {
                cachedUniqueIdPrefix = _uniqueId + UNIQUE_ID_SPLITTER;
            }
            return cachedUniqueIdPrefix;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string UniqueId
        {
            get
            {
                if (cachedUniqueId != null)
                {
                    return cachedUniqueId;
                }

                Control _namingContainer = NamingContainer;
                if (_namingContainer == null)
                {
                    cachedUniqueId = string.Empty;
                    return cachedUniqueId;
                }

                if (_namingContainer is Page)
                {
                    cachedUniqueId = Id;
                }
                else
                {
                    string uniqueIdPrefix = _namingContainer.GetUniqueIdPrefix();
                    if (uniqueIdPrefix.Length == 0)
                    {
                        cachedUniqueId = Id;
                    }
                    else
                    {
                        cachedUniqueId = uniqueIdPrefix + Id;
                    }
                }
                return cachedUniqueId;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string ClientId
        {
            get
            {
                if (cachedClientId != null)
                {
                    return cachedClientId;
                }

                string uniqueId = UniqueId;
                if ((uniqueId != null) && (uniqueId.IndexOf(UNIQUE_ID_SPLITTER) >= 0))
                {
                    cachedClientId = uniqueId.Replace(UNIQUE_ID_SPLITTER, CLIENT_ID_SPLITTER);
                }
                else
                {
                    cachedClientId = uniqueId;
                }
                return cachedClientId;
            }
        }

        /// <summary>
        /// 是否显示客户端标识
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool IsShowClientId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Control SetIsShowClientId(bool value)
        {
            IsShowClientId = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Jquery()
        {
            return $"$('#{ClientId}')";
        }

        /// <summary>
        /// 递归清除全局唯一标识缓存（包括服务器端标识，客户端标识以及服务器端标识前缀）
        /// </summary>
        internal void ClearCachedUniqueIdRecursive()
        {
            cachedUniqueIdPrefix = null;
            cachedUniqueId = null;
            cachedClientId = null;
            if (isNamingContainer && allocatedNamingControls != null)
            {
                foreach (Control control in allocatedNamingControls)
                {
                    control.ClearCachedUniqueIdRecursive();
                }
            }
        }

        /// <summary>
        /// 清除本地标识（清除命名容器、缓存的本地标识、所属页面），在控件删除时调用
        /// </summary>
        private void ClearIdRecursive()
        {
            namingContainer = null;
            cachedId = null;
            page = null;
            foreach (Control child in Controls)
            {
                child.ClearIdRecursive();
            }
        }

        /// <summary>
        /// 清除并重新获得分配本地标识（清除命名容器、缓存的本地标识、所属页面），在控件加入时调用
        /// </summary>
        /// <param name="newPage"></param>
        private void ClearAndEnsureIdRecursive(Page newPage)
        {
            namingContainer = null;
            cachedId = null;
            page = newPage;
            EnsureId();
            foreach (Control child in Controls)
            {
                child.ClearAndEnsureIdRecursive(newPage);
            }
        }

        /// <summary>
        /// 清除命名容器
        /// </summary>
        internal void ClearNamingContainer()
        {
            nameIndex = 0;
            allocatedNamingControls = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private void EnsureAllocatedNamingControls()
        {
            if (allocatedNamingControls == null)
            {
                allocatedNamingControls = new NamingControlCollection();
            }
        }

        #endregion

        #region 数据资源

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataResource DataResource
        {
            get { return dataResource ??= GetOrCreateDataResource(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceId"></param>
        private void ChangeDataResourceId(Comb dataResourceId)
        {
            if (dataResource != null)
            {
                dataResource.ChangeOwnerId(dataResourceId);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Comb GetDataResourceOwnerId()
        {
            return DesignId;
        }

        /// <summary>
        /// 获取或创建数据上下文资源
        /// </summary>
        /// <returns></returns>
        private DataResource GetOrCreateDataResource()
        {
            DataResource parentDataResource;
            DataResource current;
            if (Parent == null)
            {
                parentDataResource = null;
                if (DeclearingSnippetPresenceKey != null)
                {
                    // 自定义控件布局根
                    // 这里去掉，已在DataResourceInitialize方法中处理
                    /*
                    SnippetPresence snippet = (SnippetPresence)DeclearingSnippetPresenceKey.Get(RunningContext);
                    DataResource snippetDataResource = new DataResource(DesignId, null, DataResourceCreatingType.Inherit);
                    snippet.DataResourceDeclaration.AddToResource(RunningContext, snippetDataResource);
                    current = new DataResource(DesignId, snippetDataResource, DataResourceCreatingType.Inherit);
                    */
                    current = new DataResource(DesignId);
                }
                else if (Responder != null)
                {
                    // 页面布局根
                    parentDataResource = ResponderExtension.DataResource;
                    current = new DataResource(DesignId, parentDataResource, DataResourceCreatingType.Inherit);
                }
                else
                {
                    current = new DataResource(DesignId);
                }
            }
            else
            {
                // 有上级控件时，根据上级控件数据资源来生成本级数据资源
                parentDataResource = Parent.DataResource;
                if (DataResourceCreatingType == DataResourceCreatingType.None)
                {
                    if (ReferencingPresenceKey != null)
                    {
                        // 当引用片段布局时，可能需要数据资源映射，所以新建新的数据资源
                        // 调整为继承方式，否则数据上下文根本不会新建（而是直接返回上级数据上下文，这是不对的）
                        current = new DataResource(DesignId, null, DataResourceCreatingType.Inherit, DataResourceMapping);
                    }
                    else if (DeclearingSnippetPresenceKey != null)
                    {
                        // 布局片段自身
                        current = new DataResource(DesignId, null, DataResourceCreatingType.Inherit);
                    }
                    else if (PreDataSourcesEnable || DataSourcesEnable)
                    {
                        // 有前置数据源或后置数据源时
                        current = new DataResource(DesignId, null, DataResourceCreatingType.Inherit);
                    }
                    else
                    {
                        return parentDataResource;
                    }
                }
                else
                {
                    current = new DataResource(DesignId, parentDataResource, DataResourceCreatingType);
                }
            }

            if (PreDataSourcesEnable)
            {
                PreDataSources?.AddTo(RunningContext, current);
            }
            DataResourceInitialize(parentDataResource, current);
            if (DataSourcesEnable)
            {
                DataSources?.AddTo(RunningContext, current);
            }
            current.DebugInfo = GetType().FullName;
            return current;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected virtual void DataResourceInitialize(DataResource parent, DataResource current)
        {
            if (ReferencingPresenceKey != null)
            {
                // 引用布局片段
                SnippetPresence snippetPresence = (SnippetPresence)ReferencingPresenceKey.Get(RunningContext);
                snippetPresence.DataResourceDeclaration.AddToResource(RunningContext, current);
            }
            else if (DeclearingSnippetPresenceKey != null)
            {
                // 布局片段自身的数据资源
                SnippetPresence snippetPresence = (SnippetPresence)DeclearingSnippetPresenceKey.Get(RunningContext);
                snippetPresence.DataResourceDeclaration.AddToResource(RunningContext, current);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual DataResourceCreatingType DataResourceCreatingType
        {
            get { return dataResourceCreatingType; }
        }

        /// <summary>
        /// 是否拥有指定数据资源
        /// </summary>
        /// <param name="resourceId"></param>
        protected bool IsOwnDataResource(Comb resourceId)
        {
            return DesignId == resourceId;
        }

        /// <summary>
        /// 启用控件前置数据源（外部数据源）
        /// </summary>
        [AdvancedProperty]
        [PropertyDesigner(InstantSaving = true)]
        [XmlIgnoreValue(false)]
        public bool PreDataSourcesEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 前置数据源
        /// </summary>
        [AdvancedProperty]
        public ControlDataSources PreDataSources
        {
            get
            {
                if (!PreDataSourcesEnable) return null;
                return preDataSources ??= new ControlDataSources() { Control = this, IsPre = true };
            }
            set
            {
                if (value != null)
                {
                    value.Control = this;
                    value.IsPre = true;
                }
                preDataSources = value;
            }
        }

        /// <summary>
        /// 启用控件后置数据源（外部数据源）
        /// </summary>
        [AdvancedProperty]
        [PropertyDesigner(InstantSaving = true)]
        [XmlIgnoreValue(false)]
        public bool DataSourcesEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        public ControlDataSources DataSources
        {
            get
            {
                if (!DataSourcesEnable) return null;
                return dataSources ??= new ControlDataSources() { Control = this };
            }
            set
            {
                if (value != null)
                {
                    value.Control = this;
                }
                dataSources = value;
            }
        }

        #endregion

        #region 数据上下文

        /// <summary>
        /// 数据上下文是否锁定
        /// </summary>
        /// <returns></returns>
        private bool IsDataContextLocked()
        {
            return dataContextLocked && !EnsurePage().IsRaisingPostBackEvent;
        }

        /// <summary>
        /// 数据上下文
        /// </summary>
        [XmlIgnore]
        public DataContext DataContext
        {
            get
            {
                // 数据上下文锁定，不允许调用
                if (IsDataContextLocked())
                {
                    // 数据上下文处于锁定状态，请检查并移除代码中的错误调用！
                    throw new CodeException(String.Format("DataContext is locked, please check code error(Type = {0}).", GetType()));
                }
                return EnsureGetDataContext();
            }
        }

        /// <summary>
        /// 确保数据上下文
        /// </summary>
        private DataContext EnsureGetDataContext()
        {
            // 设计时不允许使用数据上下文
            if (IsDesigningControl)
            {
                // 设计时不允许使用数据上下文，请检查并移除代码中的错误调用！
                throw new CodeException(String.Format("Can't use DataContext on designing(Type = {0}).", GetType()));
            }

            if (DataContextIsDirty(dataContext))
            {
                dataContext = GetOrCreateDataContext();
#if DEBUG
                Debug.AssertIsNotNull(dataContext);
#endif
                if (dataContext == null)
                {
                    throw new CodeException(String.Format("GetOrCreateDataContext return null(Type = {0}).", GetType()));
                }
            }
            return dataContext;
        }

        /// <summary>
        /// 
        /// </summary>
        protected Comb DataContextTimestamp
        {
            get
            {
                if (Parent != null && DataResourceCreatingType == DataResourceCreatingType.None)
                {
                    return Parent.DataContextTimestamp;
                }
                return dataContextLocalTimestamp;
            }
        }

        #region 数据上下文失效

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetDataContext"></param>
        /// <returns></returns>
        private bool DataContextIsDirty(DataContext targetDataContext)
        {
            return targetDataContext == null || targetDataContext.Timestamp != DataContextTimestamp;
        }

        /// <summary>
        /// 让当前数据上下文失效
        /// </summary>
        protected void DirtyDataContext()
        {
            if (Parent != null && DataResourceCreatingType == DataResourceCreatingType.None)
            {
                Parent.DirtyDataContext();
                return;
            }

            dataContextLocalTimestamp = Comb.NewComb();
        }

        /// <summary>
        /// 让指定数据项所在的数据上下文失效
        /// </summary>
        protected void DirtyDataContext<T>()
        {
            Comb resourceId = TraceBackDataResourceId(typeof(T), string.Empty);
            DirtyDataContext(resourceId);
        }

        /// <summary>
        /// 让指定数据项所在的数据上下文失效
        /// </summary>
        /// <param name="dataType"></param>
        protected void DirtyDataContext(Type dataType)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            Comb resourceId = TraceBackDataResourceId(dataType, string.Empty);
            DirtyDataContext(resourceId);
        }

        /// <summary>
        /// 让指定数据项所在的数据上下文失效
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="itemKey"></param>
        protected void DirtyDataContext<T>(string itemKey)
        {
#if DEBUG
            ArgumentValidation.CheckNull(nameof(itemKey), itemKey);
#endif
            Comb resourceId = TraceBackDataResourceId(typeof(T), itemKey);
            DirtyDataContext(resourceId);
        }

        /// <summary>
        /// 让指定数据项所在的数据上下文失效
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="itemKey"></param>
        protected void DirtyDataContext(Type dataType, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            Comb resourceId = TraceBackDataResourceId(dataType, itemKey);
            DirtyDataContext(resourceId);
        }

        /// <summary>
        /// 追溯数据所属的数据资源标识
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public Comb TraceBackDataResourceId(Type dataType, string itemKey)
        {
            Comb resourceOwnerId = DataResource.Items.GetOwnerId(dataType, itemKey);
            // 向上找到资源所在的控件
            Control control = this;
            while(control.DataResource.OwnerId != resourceOwnerId)
            {
                control = control.Parent;
                if (control == null)
                {
                    // 不太可能找不到，一定是代码错误
                    throw new NotSupportedException();
                }
            }
            return control.EnsureDataResourceId(dataType, itemKey);
        }

        /// <summary>
        /// 让指定数据项所在的数据上下文失效，找不到时忽略
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="itemKey"></param>
        protected void TryDirtyDataContext(Type dataType, string itemKey)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
#if DEBUG
            ArgumentValidation.CheckNull(nameof(itemKey), itemKey);
#endif
            Comb resourceId = TryTraceBackDataResourceId(dataType, itemKey);
            if (resourceId != Comb.Empty)
            {
                DirtyDataContext(resourceId);
            }
        }

        /// <summary>
        /// 追溯数据所属的数据资源标识，找不到时返回空
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        public Comb TryTraceBackDataResourceId(Type dataType, string itemKey)
        {
            Comb resourceOwnerId;
            if (!DataResource.Items.TryGetOwnerId(false, dataType, itemKey, out resourceOwnerId))
            {
                return Comb.Empty;
            }

            // 向上找到资源所在的控件
            Control control = this;
            while (control.DataResource.OwnerId != resourceOwnerId)
            {
                control = control.Parent;
                if (control == null)
                {
                    // 不太可能找不到，一定是代码错误
                    throw new NotSupportedException();
                }
            }
            return control.EnsureDataResourceId(dataType, itemKey);
        }

        /// <summary>
        /// 本方法用于派生类重载，对数据加工导致变化的数据进行有效追溯
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        protected virtual Comb EnsureDataResourceId(Type dataType, string itemKey)
        {
            return DataResource.OwnerId;
        }

        /// <summary>
        /// 让指定数据上下文失效
        /// </summary>
        /// <param name="resourceId"></param>
        public void DirtyDataContext(Comb resourceId)
        {
            if (IsOwnDataResource(resourceId))
            {
                DataContext dirting = DataContext;
                // 递归重置本身及下级控件的数据上下文时间戳记
                Recursive(delegate(Control control)
                                 {
                                     // 重新设置控件的数据上下文时间戳记
                                     control.dataContextLocalTimestamp = Comb.NewComb();
                                 });
                OnDirtyDataContext(dirting);
                return;
            }

            // 向上查找，直到找到与资源标识匹配的控件
            if (Parent != null)
            {
                Parent.DirtyDataContext(resourceId);
            }
        }

        /// <summary>
        /// 让指定数据上下文失效时调用
        /// </summary>
        /// <param name="dirtyDataContext"></param>
        protected virtual void OnDirtyDataContext(DataContext dirtyDataContext)
        {
        }

        #endregion

        /// <summary>
        /// 正在初始化数据上下文
        /// </summary>
        protected bool DataContextIsInitializing
        {
            get
            {
                if (DataResourceCreatingType == DataResourceCreatingType.None)
                {
                    return Parent != null && Parent.DataContextIsInitializing;
                }
                return dataContextIsInitializing;
            }
        }

        /// <summary>
        /// 获取或创建数据上下文
        /// </summary>
        /// <returns></returns>
        private DataContext GetOrCreateDataContext()
        {
            if (dataContextInitializingException != null)
            {
                throw new DataContextException("DataContext fail to initialing.", dataContextInitializingException);
            }

            Logger.Start($"{nameof(GetOrCreateDataContext)} {NameInLog}", nameof(GetOrCreateDataContext));
            try
            {
                DataContext parentDataContext;

                // 根控件的上级数据上下文为空，所以这时候不能直接返回上级数据上下文，应创建新的数据上下文。
                if (DataResourceCreatingType == DataResourceCreatingType.None)
                {
                    if (Parent != null)
                    {
                        parentDataContext = Parent.EnsureGetDataContext();
                        if (parentDataContext != null && (DataResourceMapping == null || DataResourceMapping.IsEmpty)
                            && !PreDataSourcesEnable && !DataSourcesEnable)
                        {
                            return EnsureInvokeDataContextFirstUsing(parentDataContext);
                        }
                    }
                    else
                    {
                        if (Responder != null)
                        {
                            ResponderExtension responderExtension = Responder.GetExtension(RunningContext);
                            parentDataContext = responderExtension.CreateDataContext(RunningContext, Page.HttpContext);
                        }
                        else
                        {
                            parentDataContext = null;
                        }
                    }
                }
                else
                {
                    parentDataContext = Parent?.EnsureGetDataContext();
                }

                // 死循环检测
                if (dataContextIsCreating)
                {
                    if (dataContextIsInitializing && initializingDataContext != null)
                    {
                        return initializingDataContext;
                    }
                    // 发生死循环
                    throw new CodeException(String.Format("Endless loop(Type = {0}).", GetType()));
                }

                dataContextIsCreating = true;
                try
                {
                    // 展平时，需要获取在父级数据上下文中的索引数
                    DataContext current = DataResourceCreatingType == DataResourceCreatingType.InheritFlatten
                                                     ? new DataContext(DataResource, parentDataContext, dataContextLocalTimestamp, ((IDataContextFlattenControl)this).GetIndex())
                                                     : new DataContext(DataResource, parentDataContext, dataContextLocalTimestamp, 0);
                    dataContextIsInitializing = true;
                    initializingDataContext = current;
                    try
                    {
                        // 先前置补充数据源
                        if (PreDataSourcesEnable)
                        {
                            PreDataSources?.Prepare(RunningContext, current, CreateExpressionContext());
                        }
                        DataContextInitialize(parentDataContext, current);
                        // 再准备后置补充数据源
                        if (DataSourcesEnable)
                        {
                            DataSources?.Prepare(RunningContext, current, CreateExpressionContext());
                        }
                    }
                    finally
                    {
                        dataContextIsInitializing = false;
                        initializingDataContext = null;
                    }
                    return EnsureInvokeDataContextFirstUsing(current);
                }
                finally
                {
                    dataContextIsCreating = false;
                }
            }
            catch(Exception ex)
            {
                dataContextInitializingException = ex;
                Logger.Error(String.Format("Fail to initialize control's DataContext ({0}, {1}).", ClientId, GetType().Name), ex);
                throw;
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected virtual void DataContextInitialize(DataContext parent, DataContext current)
        {
        }

        /// <summary>
        /// 确保调用上下文初次使用事件
        /// </summary>
        /// <param name="_dataContext"></param>
        /// <returns></returns>
        private DataContext EnsureInvokeDataContextFirstUsing(DataContext _dataContext)
        {
            if (dataContextFirstUsingInvoked)
            {
                return _dataContext;
            }
            DataContextFirstUsing?.Invoke(_dataContext, this);
            dataContextFirstUsingInvoked = true;
            return _dataContext;
        }

        /// <summary>
        /// 控件首次使用数据上下文式调用
        /// </summary>
        public event Action<DataContext, Control> DataContextFirstUsing;

        /// <summary>
        /// 控件首次使用数据上下文式调用
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <returns></returns>
        public Control AddDataContextFirstUsing<T>(Action<Control, T> action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            DataContextFirstUsing += delegate(DataContext dc, Control control)
                                                 {
                                                     T data = dc.Get<T>();
                                                     action(control, data);
                                                 };
            return this;
        }

        #region 数据上下文收集

        /// <summary>
        /// 预收集数据，本动作仅允许发生于数据上下文初始化期间。
        /// 如：收集列表页面的查询条件、分页条件等。
        /// </summary>
        /// <param name="current"></param>
        protected void ProdromalCollect(DataContext current)
        {
            if (!dataContextIsInitializing)
            {
                throw new NotSupportedException("预收集数据行为仅允许在数据上下文初始化期间发生。");
            }

            if (IsOwnDataResource(current.Resource.OwnerId))
            {
                // 收集本级
                initializingDataContext = current;
                try
                {
                    Collect(true);
                }
                finally
                {
                    initializingDataContext = null;
                }
            }
            else
            {
                // 收集上级或其它
                Collect(current.Resource.OwnerId, true);
            }
        }

        /// <summary>
        /// 对当前控件所在的数据上下文进行收集
        /// </summary>
        public void Collect()
        {
            Collect(false);
        }

        /// <summary>
        /// 对当前控件所在的数据上下文进行收集
        /// </summary>
        /// <param name="prodromal">预收集</param>
        public void Collect(bool prodromal)
        {
            if (IsOwnDataResource(DataResource.OwnerId))
            {
                CollectControlPrivate(prodromal);
                return;
            }

            // 递归向上找到当前数据上下文的提供控件
            if (Parent != null)
            {
                Parent.Collect(prodromal);
            }
        }

        /// <summary>
        /// 对指定数据上下文进行收集
        /// </summary>
        /// <param name="dataResourceOwnerId"></param>
        /// <param name="prodromal">预收集</param>
        private void Collect(Comb dataResourceOwnerId, bool prodromal)
        {
            if (IsOwnDataResource(dataResourceOwnerId))
            {
                CollectControlPrivate(prodromal);
                return;
            }

            // 递归向上找到当前数据上下文的提供控件
            if (Parent != null)
            {
                Parent.Collect(dataResourceOwnerId, prodromal);
            }
        }

        /// <summary>
        /// 收集控件上下文之后调用
        /// </summary>
        public event Action<DataContext, Control, bool> Collected;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal">预收集</param>
        private void CollectControlPrivate(bool prodromal)
        {
            // 收集数据基本上都会用到子控件，所以在收集前确保子控件已创建
            EnsureChildControls();

            // 记住当前的数据上下文的锁定状态
            bool currentDataContextLocked = dataContextLocked;
            dataContextLocked = false;
            try
            {
                if (prodromal)
                {
                    // 预收集情况下，
                    // 如果多数据源尚未准备好，多数据源展平的控件就不进行收集。
                    if (DataResourceCreatingType == DataResourceCreatingType.InheritFlatten && DataResource.Parent != null)
                    {
                        DataContext parentDataContext = DataContext.Parent;
                        IEnumerator<DataItemResource> enumerator = DataResource.Parent.MultiItems.GetRecursiveEnumerator();
                        enumerator.Reset();
                        while (enumerator.MoveNext())
                        {
                            DataItemResource dataItemResource = enumerator.Current;
                            if (dataItemResource == null)
                            {
                                continue;
                            }

                            if (!parentDataContext.ContainsMulti(dataItemResource.Type, dataItemResource.ItemKey))
                            {
                                return;
                            }
                        }
                    }
                }

                CollectControl(prodromal);
                if (Collected != null)
                {
                    Collected(DataContext, this, prodromal);
                }
            }
            finally
            {
                // 恢复原来的数据上下文锁定状态
                dataContextLocked = currentDataContextLocked;
            }
        }

        /// <summary>
        /// 控件数据上下文收集（派生类重载时，不需要调用基类）
        /// </summary>
        /// <param name="prodromal">预收集</param>
        protected virtual void CollectControl(bool prodromal)
        {
            // 忽略不可见控件
            if (Visible)
            {
                CollectChildren(prodromal);
            }
        }

        /// <summary>
        /// 收集子控件的数据上下文
        /// </summary>
        /// <param name="prodromal">预收集</param>
        protected void CollectChildren(bool prodromal)
        {
            // 回发时如果子控件有值，会自动调用EnsureChildControls()，
            // 因此这里不需要调用EnsureChildControls()。
            foreach (Control child in Controls)
            {
                child.CollectControlPrivate(prodromal);
            }
        }

        #endregion

        /// <summary>
        /// 创建表达式上下文
        /// </summary>
        /// <returns></returns>
        public ExpressionContext CreateExpressionContext()
        {
            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, ExpressionResource);
            expressionContext.Providers.Add(DataContext.CreateExpressionContextProvider());
            return expressionContext;
        }

        /// <summary>
        /// 创建表达式上下文
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        protected ExpressionContext CreateExpressionContext(DataContext current)
        {
            ArgumentValidation.CheckNull(nameof(current), current);
            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, ExpressionResource);
            expressionContext.Providers.Add(current.CreateExpressionContextProvider());
            return expressionContext;
        }

        #endregion

        #region 控件设置信息（默认具有上下级继承关系）

        /// <summary>
        /// 
        /// </summary>
        private ControlOptionsCollection ControlOptionsCollection
        {
            get { return controlOptionsCollection ??= new ControlOptionsCollection(Parent == null ? null : Parent.ControlOptionsCollection); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="options"></param>
        /// <returns></returns>
        public bool TryGetOptions<T>(out T options)
        {
            return ControlOptionsCollection.TryGet(out options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="options"></param>
        public void SetOptions<T>(T options)
        {
            ControlOptionsCollection.Set(options);
        }

        #endregion

        #region 布局

        private SnippetPresenceKey referencingPresenceKey;

        /// <summary>
        /// 片段布局标识（任何可配置控件都可以采用片段布局的方式）
        /// </summary>
        public SnippetPresenceKey ReferencingPresenceKey
        {
            get
            {
                return referencingPresenceKey;
            }
            set
            {
                // 设计期展开引用布局时，引用方控件会被标记为被引用片段的声明者（见 SnippetPresence.BeforeDesigningLoad），
                // 于是控件会同时持有该片段的声明标识和引用标识。属性保存会把控件当前的引用原样回发，
                // 原样重设不改变引用链、不会引入新的循环，必须放行；否则任何设置了引用布局的控件都无法保存属性。
                if (value != null && !value.Equals(referencingPresenceKey))
                {
                    // 片段布局会递归展开成子控件，引用的片段中若又引用了当前控件所在的片段，展开时就会无限递归
                    EnsurePresenceReferenceNotCircular(this, value);
                }
                referencingPresenceKey = value;
            }
        }

        /// <summary>
        /// 设置片段布局
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Control SetReferencingPresence(SnippetPresenceKey value)
        {
            ReferencingPresenceKey = value;
            return this;
        }

        private DataResourceMapping dataResourceMapping;

        /// <summary>
        /// 数据资源映射，将当前数据上下文转换为用于片段布局的上下文
        /// </summary>
        public DataResourceMapping DataResourceMapping
        {
            get
            {
                if (dataResourceMapping == null)
                {
                    dataResourceMapping = new DataResourceMapping();
                    AfterSetDataResourceMapping(dataResourceMapping);
                }
                return dataResourceMapping;
            }
            set
            {
                dataResourceMapping = value;
                if (value != null)
                {
                    AfterSetDataResourceMapping(value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void AfterSetDataResourceMapping(DataResourceMapping value)
        {
            value.PropertyName = nameof(DataResourceMapping);
            value.SetParentMetaModel(this);
        }

        /// <summary>
        /// 是否片段布局根控件
        /// </summary>
        [XmlIgnore]
        public bool SnippetHost
        {
            get;
            internal set;
        }

        /// <summary>
        /// 声明片段布局的布局标识（任何可配置控件都可以作为布局片的根控件布局，当作为布局片时，本属性有效）
        /// </summary>
        [XmlIgnore]
        public SnippetPresenceKey DeclearingSnippetPresenceKey
        {
            set;
            get;
        }

        /// <summary>
        /// 声明当前控件的布局的标识
        /// </summary>
        [XmlIgnore]
        protected virtual PresenceKey DeclearingPresenceKey
        {
            get { return Parent == null ? DeclearingSnippetPresenceKey : Parent.DeclearingPresenceKey; }
        }

        /// <summary>
        /// 当前控件运行使用的布局标识（区别与声明布局标识）
        /// </summary>
        /// <remarks>
        /// 1. 控件为模版根时，取模版布局标识。
        /// 2. 控件引用了模版时，取引用布局模版标识。
        /// 3. 上级不为空时，采用上级的运行布局模版标识。
        /// </remarks>
        [XmlIgnore]
        protected virtual PresenceKey RunningPresenceKey
        {
            get { return ReferencingPresenceKey ?? (Parent == null ? null : (Parent.RunningPresenceKey ?? Parent.DeclearingPresenceKey)); }
        }

        /// <summary>
        /// 声明当前控件的布局
        /// </summary>
        internal Presence DeclearingPresence
        {
            set { declearingPresence = value; }
        }

        #region 动态布局

        /// <summary>
        /// 动态布局（部位信息），为空表示不采用动态布局
        /// </summary>
        [PropertyDesignerIgnore]
        public Comb DynamicPresence
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是动态布局
        /// </summary>
        [XmlIgnore]
        public bool HasDynamicPresence
        {
            get { return DynamicPresence != Comb.Empty; }
        }

        /// <summary>
        /// 设置动态布局
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Control SetDynamicPresence(Comb value)
        {
            DynamicPresence = value;
            return this;
        }

        #endregion

        #endregion

        #region 快捷方法

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T As<T>() where T : Control
        {
            try
            {
                return (T) this;
            }
            catch (InvalidCastException ex)
            {
                throw new InvalidCastException($"{GetType()} != {typeof(T)}", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        public Control AppendTo(ControlCollection container)
        {
            ArgumentValidation.CheckNull(nameof(container), container);
            container.Add(this);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        public T AppendTo<T>(ControlCollection container) where T : Control
        {
            ArgumentValidation.CheckNull(nameof(container), container);
            container.Add(this);
            return (T) this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public Control Append(params Control[] children)
        {
            Controls.Add(children);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        /// <returns></returns>
        public T Append<T>(params Control[] children) where T : Control
        {
            Controls.Add(children);
            return (T) this;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ControlScriptManager Script
        {
            get { return script ??= new ControlScriptManager(this); }
        }

        #region 循环引用检测

        /// <summary>
        /// 确认可以把子控件插入到父控件下。
        /// 控件不能插入自身，也不能插入到自己的下级中，否则父子链会形成循环，后续的标识/渲染/序列化递归将直接栈溢出（栈溢出无法捕获，会拖垮进程）。
        /// 判定按 W3C DOM 的语义沿父链上溯（参考 System.Xml 的 XmlNode/XContainer 在同层插入时的祖先检查），只做 O(层级) 的引用比较。
        /// </summary>
        /// <param name="parent">父控件</param>
        /// <param name="child">子控件</param>
        internal static void EnsureNoCircularInsert(Control parent, Control child)
        {
            ArgumentValidation.CheckNull(nameof(parent), parent);
            ArgumentValidation.CheckNull(nameof(child), child);

            if (ReferenceEquals(parent, child))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Web_UI_Control_InvalidInsert, child.GetType().Name, parent.GetType().Name));
            }

            // 既无父控件又无子控件的控件，不可能是任何控件的祖先，无需回溯。
            // 新增控件（绝大多数插入都是这种）走此快捷路径，不产生任何额外开销。
            if (child.Parent == null && child.Controls.Count == 0)
            {
                return;
            }

            int depth = 0;
            for (Control current = parent.Parent; current != null; current = current.Parent)
            {
                if (ReferenceEquals(current, child))
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Web_UI_Control_InvalidInsert, child.GetType().Name, parent.GetType().Name));
                }

                if (++depth > MAX_CONTROL_HIERARCHY_DEPTH)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Web_UI_Control_HierarchyBroken, depth));
                }
            }
        }

        /// <summary>
        /// 确认控件引用指定布局片段时不会形成循环引用。
        /// 片段布局的引用会递归展开成子控件（设计时和运行时都会），一旦片段之间互相引用（A→B→A）或片段引用自身，展开将无限递归。
        /// </summary>
        /// <param name="host">引用布局片段的控件</param>
        /// <param name="target">被引用的布局片段标识</param>
        internal static void EnsurePresenceReferenceNotCircular(Control host, PresenceKey target)
        {
            ArgumentValidation.CheckNull(nameof(host), host);
            if (target == null)
            {
                return;
            }

            // 自身及祖先所归属的布局片段
            bool isSelf = true;
            int depth = 0;
            for (Control current = host; current != null; current = current.Parent)
            {
                // 自己本身就在该片段内部，再引用该片段即为自引用
                if (current.DeclearingSnippetPresenceKey != null && current.DeclearingSnippetPresenceKey.Equals(target))
                {
                    throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_Presence_CircularReference, target, depth));
                }

                // 祖先链上已经引用过该片段（自身除外：自身的引用键正是本次要设置的引用）
                if (!isSelf && current.ReferencingPresenceKey != null && current.ReferencingPresenceKey.Equals(target))
                {
                    throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_Presence_CircularReference, target, depth));
                }

                if (++depth > MAX_PRESENCE_REFERENCING_DEPTH)
                {
                    throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_Presence_CircularReference, target, depth));
                }

                isSelf = false;
            }
        }

        #endregion

        /// <summary>
        /// 子控件加入父控件集合后调用
        /// </summary>
        /// <param name="child"></param>
        internal void AddedControl(Control child)
        {
#if DEBUG
            Debug.AssertIsNotNull(child);
#endif

            EnsureNoCircularInsert(this, child);

            if (child.Parent != null)
            {
                child.Parent.Controls.Remove(child);
            }

            child.parentControl = this;
            child.ClearAndEnsureIdRecursive(Page);
            child.ClearCachedUniqueIdRecursive();
            child.controlOptionsCollection = null;

            // 确保新加入的子控件与父控件生命期一致
            child.EnsureToTargetLifePeriod(LifePeriod);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="child"></param>
        internal static void RemovedControl(Control child)
        {
#if DEBUG
            Debug.AssertIsNotNull(child);
#endif
            child.parentControl = null;
            child.page = null;
            child.ClearIdRecursive();
            child.ClearCachedUniqueIdRecursive();
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreStaticIf(typeof (ControlsXmlIgnorePredict))]
        public ControlCollection Controls
        {
            get { return controls; }
        }

        #region 可见性

        /// <summary>
        /// 可见性
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Visible
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 设置可见性
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Control SetVisible(bool value)
        {
            Visible = value;
            return this;
        }

        /// <summary>
        /// 条件可见性
        /// </summary>
        [PropertyDesigner(DataType2 = typeof (LogicalExpression))]
        public Expression VisibleCondition
        {
            get { return visibleCondition; }
            set { visibleCondition = value; }
        }

        /// <summary>
        /// 获取已估值计算后的可见性
        /// </summary>
        /// <returns></returns>
        private bool EnsureEvaluateVisible()
        {
            if (!Visible)
            {
                return false;
            }

            if (VisibleCondition == null)
            {
                return true;
            }

            Visible = VisibleCondition.Evaluate<bool>(RunningContext, CreateExpressionContext());
            return Visible;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public HttpRequest Request
        {
            get { return EnsurePage().HttpContext.Request; }
        }

        /// <summary>
        /// 是否正在处理请求（区别与刚创建IHttpHandler或还未加入控件树的控件）
        /// </summary>
        public bool IsProcessingRequest
        {
            get => Page != null && Page.HttpContext != null;
        }

        /// <summary>
        /// 获取前先确保Request是否为空
        /// </summary>
        [XmlIgnore]
        public RequestNameValueAccessObject QueryString
        {
            get { return EnsurePage().HttpContext.Request.Query; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public RequestNameValueAccessObject Form
        {
            get { return EnsurePage().HttpContext.Request.Form; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual HttpContext HttpContext
        {
            get { return EnsurePage().HttpContext; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsCancellationRequested
        {
            get => HttpContext != null ? HttpContext.IsCancellationRequested : false;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public HttpResponse Response
        {
            get { return EnsurePage().HttpContext.Response; }
        }

        #region 查找控件

        /// <summary>
        /// 获取可设计的父级控件
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="containerName">容器名</param>
        /// <returns></returns>
        public Control GetDesignableParent(Kernel kernel, out string containerName)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            Control parent = Parent;
            if (parent == null)
            {
                containerName = null;
                return null;
            }

            // 直接上级可能是控件内部自建的容器控件（如 HtmlFieldset 的 Body 容器），它们不在布局中，
            // 不参与设计，因此需要继续向上查找第一个可设计的祖先控件
            Control designParent = ControlAnatomy.NullSafeGetDesignableParent(this);
            if (designParent == null)
            {
                containerName = null;
                return null;
            }

            ControlAnatomy controlAnatomy;
            if (!ControlAnatomy.GetPool(kernel).TryGet(designParent.GetType(), out controlAnatomy) || !controlAnatomy.HasChildrenProperty)
            {
                // 上级为单容器控件
                containerName = null;
                return designParent;
            }

            // 上级为多容器控件：找出设计意义上持有当前控件的子容器（中间可能隔着内部容器控件）
            foreach (ControlChildrenPropertyAnatomy ccpa in controlAnatomy.ChildrenProperties)
            {
                ControlCollection children = (ControlCollection)ccpa.Property.GetValue(designParent);
                if (children != null && children.Contains(this))
                {
                    containerName = ccpa.Property.Name;
                    return designParent;
                }
            }

            if (!ReferenceEquals(parent, designParent))
            {
                // 结构异常：控件隔在内部容器控件里，却找不到它所属的设计容器
                throw new CodeException($"Control {designParent.GetType()} cannot find child: {GetType()}.");
            }

            containerName = null;
            return designParent;
        }

        /// <summary>
        /// 查找控件（会导致控件调用EnsureChildControls）
        /// </summary>
        /// <param name="uniqueId"></param>
        /// <returns></returns>
        public Control FindControl(string uniqueId)
        {
            ArgumentValidation.CheckNull(nameof(uniqueId), uniqueId);

            string[] names = uniqueId.Split(UNIQUE_ID_SPLITTER);
            return FindControl(names, 0);
        }

        /// <summary>
        /// 查找控件（会导致控件调用EnsureChildControls）
        /// </summary>
        /// <param name="names"></param>
        /// <param name="nameOffset"></param>
        /// <returns></returns>
        protected Control FindControl(string[] names, int nameOffset)
        {
            EnsureChildControls();

            // 查找控件，都是通过命名容器来查找的。
            // 因为控件的名字，都在所属命名容器中进行了登记。
            if (!IsNamingContainer)
            {
                Control _namingContainer = NamingContainer;
                if (_namingContainer != null)
                {
                    return _namingContainer.FindControl(names, nameOffset);
                }
                return null;
            }

            // 尚未实例化命名注册对象，说明没有任何下级控件可供查找，直接返回空值。
            if (allocatedNamingControls == null)
            {
                return null;
            }

            // 确保有动态布局或引用布局的下级控件均已加载子控件
            // 注意下级子控件的加载动作可能会导致allocatedNamingControls成员增加，而新增的下级成员也要确保已加载子控件
            int index = 0;
            while (index < allocatedNamingControls.Count)
            {
                Control child = allocatedNamingControls[index];
                if (child.HasDynamicPresence || child.ReferencingPresenceKey != null)
                {
                    child.EnsureChildControls();
                }
                index++;
            }

            // 查找指定名字的下级控件，找不到返回空
            Control current;
            if (!allocatedNamingControls.TryGet(names[nameOffset], out current))
            {
                return null;
            }

            int nextOffset = nameOffset + 1;
            // 已到最后一段则返回结果；否则继续查找下一层
            return nextOffset == names.Length ? current : current.FindControl(names, nextOffset);
        }

        /// <summary>
        /// 查找指定类型的控件（仅查找已有的控件）
        /// </summary>
        /// <returns>符合的控件，找不到返回null</returns>
        public T FindControl<T>() where T: Control
        {
            if (this is T result)
            {
                return result;
            }

            // 查找下级
            foreach(Control child in Controls)
            {
                T childResult = child.FindControl<T>();
                if (childResult != null)
                {
                    return childResult;
                }
            }

            return null;
        }

        /// <summary>
        /// 查找指定类型的控件（仅查找已有的控件）
        /// </summary>
        /// <param name="designId"></param>
        /// <returns></returns>
        public T FindControl<T>(Comb designId) where T : Control
        {
            if (this is T result && result.designId == designId)
            {
                return result;
            }

            // 查找下级
            foreach (Control child in Controls)
            {
                T childResult = child.FindControl<T>(designId);
                if (childResult != null)
                {
                    return childResult;
                }
            }

            return null;
        }

        /// <summary>
        /// 查找本级、直接和间接上级中第一个符合类型的控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Closest<T>() where T: Control
        {
            // 查找本级和上级
            Control current = this;
            while(current != null)
            {
                if (current is T result)
                {
                    return result;
                }
                current = current.Parent;
            }
            return null;
        }

        /// <summary>
        /// 查找本级、直接和间接上级中第一个符合类型的控件
        /// </summary>
        /// <param name="filter"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Closest<T>(Predicate<T> filter) where T : Control
        {
            // 查找本级和上级
            Control current = this;
            while (current != null)
            {
                if (current is T result && (filter == null || filter(result)))
                {
                    return result;
                }
                current = current.Parent;
            }
            return null;
        }

        #endregion

        #region 控件生命期

        /// <summary>
        /// 登记控件上发生的异常，以便于统一处理
        /// </summary>
        /// <param name="ex"></param>
        internal void Register(Exception ex)
        {
            Logger.Error(ex);
            if (Page != null)
            {
                Page.ExceptionManager.Register(this, ex);
            }
        }

        /// <summary>
        /// 登记控件上发生的异常，以便于统一处理（同时写入一个标记错误的徽标）
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="ex"></param>
        internal void Register(HtmlWriter writer, Exception ex)
        {
#if DEBUG
            Debug.AssertIsNotNull(ex);
#endif
            writer.AddAttribute(HtmlAttribute.Class, "badge rounded-pill text-bg-danger");
            writer.AddAttribute(HtmlAttribute.Title, $"发生异常：{EaException.Brief(ex)}");
            writer.RenderBeginTag(HtmlTag.Span);
            writer.Write("!");
            writer.RenderEndTag();

            Register(ex);
        }


        /// <summary>
        /// 确保当前控件的生命期阶段已达目标生命期阶段
        /// </summary>
        /// <param name="targetLifePeriod"></param>
        private void EnsureToTargetLifePeriod(ControlLifePeriod targetLifePeriod)
        {
            // 当前已达目标阶段，无需处理
            if (LifePeriod >= targetLifePeriod)
            {
                return;
            }

            if (LifePeriod < ControlLifePeriod.Ready && targetLifePeriod >= ControlLifePeriod.Ready)
            {
                ReadyRecursiveInternal();                
            }

            if (LifePeriod < ControlLifePeriod.PreRender && targetLifePeriod >= ControlLifePeriod.PreRender)
            {
                PreRenderRecursiveInternal();
            }
        }

        #region 创建子控件（适用于运行态和设计态）

        /// <summary>
        /// 是否抛出异常（运行时且（当前为页面或者布局不可配置））
        /// </summary>
        /// <returns></returns>
        private bool IsThrowException()
        {
            return !IsDesigningControl && (this is AbstractPageControl || !Responder.Mold.Configurable);
        }

        /// <summary>
        /// 设置子控件为已创建状态，避免重复调用创建。
        /// 一般用于在数据绑定式创建之后，避免重复调用创建子控件。
        /// </summary>
        protected void SetChildControlsCreated()
        {
            childControlsCreated = true;
        }

        /// <summary>
        /// 确保创建子控件（不允许使用数据上下文）
        /// </summary>
        internal protected void EnsureChildControls()
        {
            if (childControlsCreated)
            {
                return;
            }

            // 记住当前数据上下文锁定状态，并锁住当前数据上下文
            bool currentDataContextLocked = dataContextLocked;
            dataContextLocked = true;
            Logger.Start($"{nameof(CreateChildControls)} {NameInLog}", nameof(CreateChildControls));
            try
            {
                CreateChildControls();
                // FindControl之后获取回发值时，需要设置一些必要的属性值，可以在Ready阶段处理
                EnsureToTargetLifePeriod(ControlLifePeriod.Ready);
            }
            catch (Exception ex)
            {
                Register(ex);
            }
            finally
            {
                Logger.Stop();
                childControlsCreated = true;
                // 恢复数据上下文的锁定状态
                dataContextLocked = currentDataContextLocked;
            }
        }

        /// <summary>
        /// 创建子控件，本方法中不能调用数据上下文，属于静态创建动作
        /// </summary>
        protected internal virtual void CreateChildControls()
        {
            if (IsDesigningControl)
            {
                return;
            }

            // 动态布局仅作为生成模版，并不实际加载
            /*
            if (HasDynamicPresence)
            {
                try
                {
                    DynamicPresenceManager.GetInstance(Kernel).InternalLoad(RunningContext, false, Parent, this);
                }
                catch(Exception ex)
                {
                    Logger.Error(ex);
                    Register(ex);
                }
                return;
            }*/

            if (ReferencingPresenceKey != null)
            {
                // 展开前判定：引用的片段布局内容里若又引用了它自己（或祖先链上已经引用过它），展开会无限递归
                EnsurePresenceReferenceNotCircular(this, ReferencingPresenceKey);

                Presence snippetPresence;
                if (ReferencingPresenceKey.TryGet(RunningContext, out snippetPresence))
                {
                    snippetPresence.Load(RunningContext, this);
                    return;
                }
            }
        }

        #endregion

        #region 预备处理（适用于运行态和设计态，不允许使用数据上下文）

        /// <summary>
        /// 预备处理（适用于运行态，不允许使用数据上下文）
        /// </summary>
        internal void ReadyRecursiveInternal()
        {
            // 锁住数据上下文，不允许使用
            dataContextLocked = true;
            Logger.Start($"{nameof(Ready)} {NameInLog}", nameof(Ready));
            try
            {
                if (IsCancellationRequested)
                {
                    return;
                }

                if (IsDesigningControl)
                {
                    ReadyOnDesigning();
                    foreach (Control child in Controls)
                    {
                        child.ReadyRecursiveInternal();
                    }
                }
                else
                {
                    if (Visible)
                    {
                        Ready();
                        foreach (Control child in Controls)
                        {
                            child.ReadyRecursiveInternal();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to ready control ({UniqueId}).", ex);
                Register(ex);
            }
            finally
            {
                Logger.Stop();
                LifePeriod = ControlLifePeriod.Ready;
                // 自此解除数据上下文的锁定
                dataContextLocked = false;
            }
        }

        /// <summary>
        /// 预备方法（适用于运行态，不允许使用数据上下文）
        /// </summary>
        /// <remarks>可以在此设定控件可见性，避免数据绑定。</remarks>
        protected internal virtual void Ready()
        {
        }

        /// <summary>
        /// 预备方法（适用于设计态，不允许使用数据上下文）
        /// </summary>
        /// <remarks>可以在此设定控件可见性，避免数据绑定。</remarks>
        protected internal virtual void ReadyOnDesigning()
        {
            Ready();
        }

        #endregion

        #region 呈现前处理（适用于运行态）

        /// <summary>
        /// 递归进行呈现前处理（适用于运行态）
        /// </summary>
        internal void PreRenderRecursiveInternal()
        {
            EnsureToTargetLifePeriod(ControlLifePeriod.Ready);

            Logger.Start($"{nameof(PreRender)} {NameInLog}", nameof(PreRender));
            try
            {
                // 设计状态下简单处理
                if (IsDesigningControl)
                {
                    PreRenderOnDesigning();
                    if (controls != null)
                    {
                        foreach (Control child in Controls)
                        {
                            child.PreRenderRecursiveInternal();
                        }
                    }
                    return;
                }

                try
                {
                    if (!EnsureEvaluateVisible() || IsCancellationRequested)
                    {
                        return;
                    }

                    // 执行数据绑定事件
                    if (DataBinding != null)
                    {
                        DataBinding(DataContext, this);
                    }
                    dataBinded = true;

                    // 处理数据岛
                    if (IsOwnDataResource(DataResource.OwnerId))
                    {
                        foreach (DataItemResource itemResource in DataResource.Items)
                        {
                            if (!itemResource.InIsland)
                            {
                                continue;
                            }

                            DataItem dataItem;
                            if (DataContext.LocalTryGet(itemResource, out dataItem))
                            {
                                Script.RegisterIsland(dataItem);
                            }
                        }
                    }
                }
                catch (UnauthorizedException)
                {
                    // 未授权异常，不拦截
                    throw;
                }
                catch(Exception ex)
                {
                    Logger.Error($"Fail to data binding or context in prerender control ({UniqueId}, {GetType().Name}).", ex);
                    Register(ex);
                }

                PreRender();

                if (Visible && controls != null && !IsCancellationRequested)
                {
                    foreach (Control child in Controls)
                    {
                        child.PreRenderRecursiveInternal();
                    }
                }
            }
            catch (UnauthorizedException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to prerender control ({UniqueId}, {GetType().Name}).", ex);
                Register(ex);
            }
            finally
            {
                Logger.Stop();
                LifePeriod = ControlLifePeriod.PreRender;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void PreRenderOnDesigning()
        {
        }

        /// <summary>
        /// 呈现前调用方法
        /// </summary>
        /// <remarks>依赖于数据绑定（赋值）之后的处理，请在本方法中实现，如：脚本注册等。</remarks>
        protected internal virtual void PreRender()
        {
        }

        /// <summary>
        /// 数据上下文绑定事件
        /// </summary>
        private event Action<DataContext, Control> DataBinding;
        private bool dataBinded;

        /// <summary>
        /// 添加数据上下文绑定事件
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public Control AddDataBinding(Action<DataContext, Control> action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            if (LifePeriod >= ControlLifePeriod.PreRender)
            {
                // 已经执行绑定时，采用补充执行绑定的方式，去掉原来抛异常的方式
                if (dataBinded)
                {
                    try
                    {
                        action(DataContext, this);
                    }
                    catch(Exception ex)
                    {
                        // 增强容错性
                        Logger.Error($"Fail to execute control's data binding ({UniqueId}).", ex);
                        Register(ex);
                    }
                }
            }
            DataBinding += action;
            return this;
        }

        /// <summary>
        /// 添加数据上下文绑定事件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <returns></returns>
        public Control AddDataBinding<T>(Action<Control, T> action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            AddDataBinding(delegate(DataContext dc, Control control)
                                    {
                                        IDataControl dataControl = control as IDataControl;
                                        T data = dc.Get<T>(dataControl != null ? dataControl.DataName : String.Empty);
                                        action(control, data);
                                    });
            return this;
        }

        #endregion

        #region 呈现（适用于运行态和设计态）

        /// <summary>
        /// 当前控件是否在PageRoot之下
        /// </summary>
        /// <returns></returns>
        private bool IsUnderRoot()
        {
            if (this is PageRoot)
            {
                return true;
            }

            if (Parent == null)
            {
                return false;
            }

            return Parent.IsUnderRoot();
        }

        /// <summary>
        /// 当前控件是否在PageMain之下
        /// </summary>
        /// <returns></returns>
        private bool IsUnderMain()
        {
            if (this is PageMain)
            {
                return true;
            }

            if (Parent == null)
            {
                return false;
            }

            return Parent.IsUnderMain();
        }

        /// <summary>
        /// 是否正常呈现
        /// </summary>
        /// <param name="writer"></param>
        /// <returns></returns>
        private bool IsRenderNormally(HtmlWriter writer)
        {
            // 未指定任何目标
            if (string.IsNullOrEmpty(writer.TargetClientId))
            {
                return true;
            }

            // 指定目标为PageMain，且当前控件在PageMain范围内
            if (writer.TargetClientId == "main")
            {
                return IsUnderMain();
            }

            if (writer.TargetClientId == CLIENT_ID_SPLITTER_STR)
            {
                // 快速判断是否在模板或Main下
                return IsUnderRoot();
            }

            // 指定其它目标控件，且当前控件在目标控件范围内
            return ClientId.StartsWith(writer.TargetClientId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void RenderControl(HtmlWriter writer)
        {
            EnsureToTargetLifePeriod(ControlLifePeriod.PreRender);

            if (IsCancellationRequested)
            {
                return;
            }

            // 注意：设计时控件除外
            if (!Visible && !IsDesigningControl)
            {
                return;
            }

            Logger.Start($"{nameof(RenderControl)} {NameInLog}", nameof(RenderControl));
            try
            {
                EnsureChildControls();

                if (IsDesigningControl)
                {
                    RenderOnDesigning(writer);
                }
                else
                {
                    if (IsRenderNormally(writer))
                    {
                        // 正常呈现
                        Script.RenderResources(writer);
                        Script.RenderBeforeCssJs(writer);
                        try
                        {
                            Render(writer);
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"Fail to render ({UniqueId}, {GetType().Name}).", ex);
                            Register(ex);
                        }
                        Script.RenderAfterJs(writer);
                    }
                    else
                    {
                        // 不呈现本级，直接调用下级的呈现
                        foreach(Control child in Controls)
                        {
                            child.RenderControl(writer);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Fail to render control ({UniqueId}, {GetType().Name}).", ex);
                Register(ex);
            }
            finally
            {
                Logger.Stop();
                LifePeriod = ControlLifePeriod.Render;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal virtual void RenderOnDesigning(HtmlWriter writer)
        {
            Render(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void Render(HtmlWriter writer)
        {
            RenderChildren(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderChildren(HtmlWriter writer)
        {
            if (controls == null)
            {
                return;
            }

            foreach (Control control in controls)
            {
                control.RenderControl(writer);
            }
        }

        /// <summary>
        /// 呈现记录批量选择内容的隐藏输入框
        /// </summary>
        /// <param name="writer"></param>
        protected void RenderBatchChoiceInput(HtmlWriter writer)
        {
            if (!IsDesigningControl && DataResource.Items.Contains<BatchChoice>() && DataContext.Contains<BatchChoice>())
            {
                BatchChoice batchChoice = DataContext.Get<BatchChoice>();
                writer.AddAttribute(HtmlAttribute.Type, "hidden");
                writer.AddAttribute(HtmlAttribute.Id, batchChoice.InputClientId);
                writer.AddAttribute(HtmlAttribute.Name, batchChoice.InputUniqueId);
                if (IsPostBack)
                {
                    string value;
                    if (Form.TryGet(batchChoice.InputUniqueId, out value))
                    {
                        writer.AddAttribute(HtmlAttribute.Value, value);
                    }
                    else
                    {
                        writer.AddAttribute(HtmlAttribute.Value, "[]");
                    }
                }
                else
                {
                    writer.AddAttribute(HtmlAttribute.Value, "[]");
                }
                writer.RenderBeginTag(HtmlTag.Input);
                writer.RenderEndTag();
            }
        }

        #endregion

        #endregion

        #region 复制属性

        /// <summary>
        /// 复制属性到目标控件
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="target"></param>
        public void CopyPropertiesTo(Kernel kernel, Control target)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(target), target);

            ControlAnatomy currentAnatomy, targetAnatomy;
            if (!ControlAnatomy.GetPool(kernel).TryGet(GetType(), out currentAnatomy)
                || !ControlAnatomy.GetPool(kernel).TryGet(target.GetType(), out targetAnatomy))
            {
                // 仅复制Control控件包含的属性
                CopyBasePropertiesTo(kernel, target);
                return;
            }

            foreach(ControlValuePropertyAnatomy cacvpa in currentAnatomy.ValueProperties)
            {
                if (cacvpa.XmlProperty.PropertyInfo.GetMethod == null)
                {
                    // 无获取方法
                    continue;
                }

                ControlValuePropertyAnatomy tacvpa;
                if (!targetAnatomy.TryGetValueProperty(cacvpa.XmlProperty.Name, out tacvpa)
                    // 类型不一致
                    || cacvpa.XmlProperty.DataType != tacvpa.XmlProperty.DataType
                    // 无设置方法
                    || tacvpa.XmlProperty.PropertyInfo.SetMethod == null)
                {
                    // 属性不匹配或无法复制属性
                    continue;
                }

                object value = cacvpa.XmlProperty.GetValue(this);
                if (value == null)
                {
                    continue;
                }


                if (XmlClass.GetPool(kernel).Contains(tacvpa.XmlProperty.DataType))
                {
                    tacvpa.XmlProperty.SetValue(target, XmlUtil.Clone(kernel, value));
                }
                else
                {
                    tacvpa.XmlProperty.SetValue(target, value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="target"></param>
        private void CopyBasePropertiesTo(Kernel kernel, Control target)
        {
            target.PreDataSourcesEnable = PreDataSourcesEnable;
            if (PreDataSourcesEnable)
            {
                target.PreDataSources = XmlUtil.Clone(kernel, target.PreDataSources);
            }

            target.DataSourcesEnable = DataSourcesEnable;
            if (DataSourcesEnable)
            {
                target.DataSources = XmlUtil.Clone(kernel, target.DataSources);
            }

            if (DesignIdIsAssigned)
            {
                target.DesignId = DesignId;
            }
            target.DesignTitle = DesignTitle;
            target.ModelComment = ModelComment;
        }

        #endregion

        #region 设计类方法和属性

        /// <summary>
        /// 设计标识
        /// </summary>
        [AdvancedProperty]
        public Comb DesignId
        {
            get { return designId == Comb.Empty ? (designId = Comb.NewComb()) : designId; }
            set
            {
                if (designId != value && !value.IsEmpty)
                {
                    designId = value;
                    // 设计标识变化会导致数据资源的全局名发生变化
                    ChangeDataResourceId(designId);
                    DesignIdIsAssigned = true;
                }
            }
        }

        /// <summary>
        /// 设计标识为赋值生成（对比非自定义的控件或动态布局生成的控件的DesignId为自动生成）
        /// </summary>
        [XmlIgnore]
        public bool DesignIdIsAssigned
        {
            get;
            private set;
        }

        /// <summary>
        /// 设计引用标注（即可以在其它控件中引用到）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool DesignSpecial
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Control SetDesignSpecial(bool value)
        {
            DesignSpecial = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DesigningInformation GetDesigningInformation()
        {
            if (LocalDesigningInformation == null)
            {
                return Parent?.GetDesigningInformation();
            }
            return LocalDesigningInformation;
        }

        /// <summary>
        /// 
        /// </summary>
        public DesigningInformation LocalDesigningInformation
        {
            get;
            internal set;
        }

        /// <summary>
        /// 设计标题
        /// </summary>
        [XmlIgnoreValue("")]
        public string DesignTitle
        {
            get { return designTitle; }
            set { designTitle = value; }
        }

        /// <summary>
        /// 设置设计标题
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Control SetDesignTitle(string value)
        {
            DesignTitle = value;
            return this;
        }

        /// <summary>
        /// 控件是否处于设计态（区别于可设计属性，处于设计态并不一定可设计，可能只是可设计控件之下的非设计控件）
        /// </summary>
        [XmlIgnore]
        public bool IsDesigningControl
        {
            get { return Parent == null ? (isDesigningControl || IsDesignable) : ((isDesigningControl || IsDesignable) || Parent.IsDesigningControl); }
            internal set { isDesigningControl = value; }
        }

        /// <summary>
        /// 控件是否处于运行态
        /// </summary>
        public bool IsRunningControl
        {
            get { return !IsDesigningControl; }
        }

        /// <summary>aModel
        /// 是否可设计
        /// </summary>
        [XmlIgnore]
        public bool IsDesignable
        {
            get { return isDesignable; }
            internal set { isDesignable = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue("")]
        public override string ModelComment { get => base.ModelComment; set => base.ModelComment = value; }

        /// <summary>
        /// 验证控件是否正常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="throwOnError"></param>
        /// <returns></returns>
        internal bool InternalValidate(IRunningContext runningContext, bool throwOnError)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            return Validate(runningContext, throwOnError);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="throwOnError"></param>
        /// <returns></returns>
        protected virtual bool Validate(IRunningContext runningContext, bool throwOnError)
        {
            return true;
        }

        /// <summary>
        /// 初始化控件，用于设计时
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            SetDesiningRunningContext(runningContext);
            try
            {
                Initialize(runningContext);
                foreach (Control child in Controls)
                {
                    child.InternalInitialize(runningContext);
                }
            }
            catch(Exception ex)
            {
                // 这里忽略错误，因为控件错误不是大错误，直接报错会导致修复困难
                // 仅记录异常本身不足以定位出错的元数据，因此补充控件、布局与字段绑定上下文
                if (Page != null)
                {
                    Page.ExceptionManager.Register(this, ex);
                }
                string message;
                try
                {
                    message = String.Format("Control {0} initialize error. {1}", NameInLog, GetInitializeErrorContext(runningContext));
                }
                catch(Exception contextException)
                {
                    message = String.Format("Control {0} initialize error. 上下文获取失败：{1}", GetType(), contextException.Message);
                }

                // 元模型优先指向出错控件所属的布局（页面或自定义控件模板），便于从日志直接进入该布局修正；
                // 取不到布局时退回异常自身携带的元模型（如字段所属的表）。
                Presence errorPresence = null;
                try
                {
                    errorPresence = GetErrorPresence(runningContext);
                }
                catch(Exception)
                {
                    // 忽略布局上下文获取失败，不能影响原始异常日志
                }
                if (errorPresence != null)
                {
                    try
                    {
                        Logger.Error(errorPresence, message, ex);
                    }
                    catch(Exception)
                    {
                        Logger.Error(message, ex);
                    }
                }
                else
                {
                    Logger.Error(message, ex);
                }
            }
            finally
            {
                UnsetDesiningRunningContext(GetType().FullName);
            }
        }

        /// <summary>
        /// 初始化控件，用于设计时
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
            if (PreDataSources != null)
            {
                PreDataSources.Initialize(runningContext);
            }
            if (DataSources != null)
            {
                DataSources.Initialize(runningContext);
            }
        }

        #endregion

        /// <summary>
        /// 获取控件初始化异常的上下文信息（用于日志定位具体元数据）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetInitializeErrorContext(IRunningContext runningContext)
        {
            List<string> parts = new List<string>();
            parts.Add("UniqueId=" + UniqueId);
            parts.Add("ClientId=" + ClientId);
            parts.Add("ParentChain=" + GetControlChainInLog());

            try
            {
                parts.Add("Presence=" + GetPresenceInLog(runningContext));
            }
            catch(Exception ex)
            {
                parts.Add("Presence=<error: " + ex.Message + ">");
            }

            if (this is IEdataBfieldControl edataBfieldControl)
            {
                parts.Add("EntityName=" + edataBfieldControl.EntityName);
                parts.Add("BfieldName=" + edataBfieldControl.BfieldName);
                parts.Add("DataName=" + edataBfieldControl.DataName);
                parts.Add("JoinPrefix=" + edataBfieldControl.JoinPrefix);
            }
            else if (this is IBfieldControl bfieldControl)
            {
                parts.Add("EntityName=" + bfieldControl.EntityName);
                parts.Add("BfieldName=" + bfieldControl.BfieldName);
            }
            else if (this is IEntityControl entityControl)
            {
                parts.Add("EntityName=" + entityControl.EntityName);
            }

            return String.Join("; ", parts);
        }

        /// <summary>
        /// 获取控件链的日志文本（从根控件到当前控件）
        /// </summary>
        /// <returns></returns>
        private string GetControlChainInLog()
        {
            List<string> names = new List<string>();
            Control current = this;
            while (current != null && names.Count < MAX_CONTROL_HIERARCHY_DEPTH)
            {
                names.Add(current.NameInLog);
                current = current.Parent;
            }
            names.Reverse();
            return String.Join(" > ", names);
        }

        /// <summary>
        /// 获取控件所属布局的日志文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetPresenceInLog(IRunningContext runningContext)
        {
            List<string> parts = new List<string>();
            AppendPresenceKeyInLog(parts, "Referencing", ReferencingPresenceKey, runningContext);
            PresenceKey declearingKey = DeclearingPresenceKey;
            if (declearingKey != null && !declearingKey.Equals(ReferencingPresenceKey))
            {
                AppendPresenceKeyInLog(parts, "Declearing", declearingKey, runningContext);
            }
            return parts.Count == 0 ? "None" : String.Join(", ", parts);
        }

        /// <summary>
        /// 获取控件初始化异常所属的布局元模型（用于日志定位与跳转修正）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Presence GetErrorPresence(IRunningContext runningContext)
        {
            PresenceKey referencingKey = ReferencingPresenceKey;
            Presence presence;
            if (referencingKey != null && referencingKey.TryGet(runningContext, out presence) && presence != null)
            {
                return presence;
            }

            PresenceKey declearingKey = DeclearingPresenceKey;
            if (declearingKey != null && declearingKey.TryGet(runningContext, out presence) && presence != null)
            {
                return presence;
            }

            return null;
        }

        /// <summary>
        /// 追加布局标识的日志文本（显示名 + 元路径）
        /// </summary>
        /// <param name="parts"></param>
        /// <param name="label"></param>
        /// <param name="key"></param>
        /// <param name="runningContext"></param>
        private static void AppendPresenceKeyInLog(List<string> parts, string label, PresenceKey key, IRunningContext runningContext)
        {
            if (key == null)
            {
                return;
            }

            string metaPath = key.BuildMetaPath();
            try
            {
                Presence presence;
                if (key.TryGet(runningContext, out presence) && presence != null)
                {
                    string displayName = presence.GetDesigningDisplayName(runningContext);
                    if (!String.IsNullOrEmpty(displayName))
                    {
                        parts.Add(label + "=" + displayName + "(" + metaPath + ")");
                        return;
                    }
                }
            }
            catch(Exception ex)
            {
                parts.Add(label + "=" + metaPath + "(<error: " + ex.Message + ">)");
                return;
            }
            parts.Add(label + "=" + metaPath);
        }

        #region 设计时加入新控件后初始化

        /// <summary>
        /// 设计时加入新控件后初始化，加入符合当前设计环境的属性
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize4NewDesigning(IRunningContext runningContext)
        {
            Initialize4NewDesigningImpl(runningContext);
        }

        /// <summary>
        /// 设计时加入新控件后初始化
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
        }

        #endregion

        #region 中序遍历控件树

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        public void Recursive(Action<Control> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            Recursive(this, handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <param name="handler"></param>
        private static void Recursive(Control control, Action<Control> handler)
        {
            handler(control);
            foreach (Control child in control.Controls)
            {
                Recursive(child, handler);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler">返回真继续，返回假立即终止</param>
        public void Recursive(Predicate<Control> handler)
        {
            ArgumentValidation.CheckNull(nameof(handler), handler);
            Recursive(this, handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <param name="handler"></param>
        private static bool Recursive(Control control, Predicate<Control> handler)
        {
            if (!handler(control))
            {
                return false;
            }
            foreach (Control child in control.Controls)
            {
                if (!Recursive(child, handler))
                {
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region 创建方法

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="children"></param>
        /// <returns></returns>
        public static T Create<T>(params Control[] children) where T : Control, new()
        {
            T control = new T();
            foreach (Control child in children)
            {
                control.Controls.Add(child);
            }
            return control;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="after">创建后动作</param>
        /// <typeparam name="T"></typeparam>
        /// <param name="children"></param>
        /// <returns></returns>
        public static T Create<T>(Action<T> after, params Control[] children) where T : Control, new()
        {
            T control = new T();
            if (after != null)
            {
                after(control);
            }
            foreach (Control child in children)
            {
                control.Controls.Add(child);
            }
            return control;
        }

        #endregion

        #region 元模型分析

        /// <summary>
        /// 分析控件树包含的所有元模型，用于在页面上提供快捷设计入口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public List<IMetaModel> FindMetaModels(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            List<IMetaModel> metaModels = new List<IMetaModel>();
            RecursiveFindMetaModels(runningContext, metaModels);
            return metaModels;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModels"></param>
        private void RecursiveFindMetaModels(IRunningContext runningContext, List<IMetaModel> metaModels)
        {
            FindMetaModels(runningContext, metaModels);
            foreach (Control child in Controls)
            {
                child.RecursiveFindMetaModels(runningContext, metaModels);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModels"></param>
        protected virtual void FindMetaModels(IRunningContext runningContext, List<IMetaModel> metaModels)
        {
        }

        #endregion

        #region 内嵌类 - Controls属性的Xml条件忽略判断器

        /// <summary>
        /// Controls属性的Xml条件忽略判断器
        /// </summary>
        private sealed class ControlsXmlIgnorePredict : IXmlIgnoreStaticPredict
        {
            private static readonly Type ControlCollectionType = typeof (ControlCollection);

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="properties"></param>
            /// <param name="currentProperty"></param>
            /// <returns></returns>
            public bool Predict(Kernel kernel, XmlClass xmlClass, IEnumerable<XmlProperty> properties, XmlProperty currentProperty)
            {
                if (Util.ContainsAttribute<ChildfreeAttribute>(xmlClass.Type, true))
                {
                    return true;
                }

                // 存在其他类型为ControlCollection的属性时，忽略控件的Controls属性
                foreach (XmlProperty property in properties)
                {
                    if (property != currentProperty && property.PropertyInfo.PropertyType == ControlCollectionType)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        #endregion

        #region 内嵌类 - 控件表达式资源提供器

        /// <summary>
        /// 控件表达式资源提供器
        /// </summary>
        internal sealed class ExpressionResourceProvider : DataResourceToExpressionResourceProvider
        {
            private PresenceKey presenceKey;
            private Comb designId;
            private DataResource dataResource;

            /// <summary>
            /// 
            /// </summary>
            public ExpressionResourceProvider()
            {
            }

            /// <summary>
            /// 控件表达式资源提供器
            /// </summary>
            /// <param name="dataResource"></param>
            /// <param name="presenceKey"></param>
            /// <param name="designId"></param>
            public ExpressionResourceProvider(DataResource dataResource, PresenceKey presenceKey, Comb designId)
            {
                // presenceKey可能为空，比如通过程序创建加入的控件就无presenceKey（如系统页面、动态布局等）
                this.dataResource = dataResource;
                this.presenceKey = presenceKey;
                this.designId = designId;
                SetInitialized();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            protected override void InnerInitialize(IRunningContext runningContext)
            {
                base.InnerInitialize(runningContext);

                if (dataResource != null)
                {
                    return;
                }

                Presence precence = presenceKey.Get(runningContext);
                Control root = precence.CreateRoot(runningContext);
                DesigningInformation designingInformation = precence.DesigningLoad(runningContext, root);

                root.SetDesiningRunningContext(runningContext);
                try
                {
                    //root.InternalInitialize(runningContext);
                    DesigningControlInformation dci = designingInformation.Get(designId);
                    dataResource = dci.Control.DataResource;
                }
                finally
                {
                    root.UnsetDesiningRunningContext(GetType().FullName);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override DataResource DataResource
            {
                get { return dataResource; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void PostDeserialize(Kernel kernel, string[] arguments)
            {
                base.PostDeserialize(kernel, arguments);
                presenceKey = kernel.Plain.Deserialize<PresenceKey>(arguments[1]);
                designId = kernel.Plain.Deserialize<Comb>(arguments[2]);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void AppendArguments(Kernel kernel, List<string> arguments)
            {
                base.AppendArguments(kernel, arguments);
                arguments.Add(kernel.Plain.Serialize(presenceKey));
                arguments.Add(Plain.Serialize(designId));
            }
        }

        /// <summary>
        /// 根据指定单项数据，创建查询表达式资源提供器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="itemKey"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        protected ExpressionResource CreateQueryExpressionResourceBySingle<T>(IRunningContext runningContext, string itemKey, string alias)
        {
            ExpressionResource expressionResource = new ExpressionResource(ExpressionResource);
            DataItemResource dataItemResource = DataResource.Items.Get<T>(itemKey);
            expressionResource.Providers.Add(new ExpressionResourceProvider(DataResource, DeclearingPresenceKey, DesignId));
            expressionResource.Queriables.Set(dataItemResource.GlobalName);
            return expressionResource;
        }

        /// <summary>
        /// 根据指定多项数据，创建查询表达式资源提供器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="itemKey"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        internal protected ExpressionResource CreateQueryExpressionResourceByMulti<T>(IRunningContext runningContext, string itemKey, string alias)
        {
            ExpressionResource expressionResource = new ExpressionResource(ExpressionResource);
            DataItemResource dataItemResource = DataResource.MultiItems.Get<T>(itemKey);
            expressionResource.Providers.Add(new QueryExpressionResourceProvider(DataResource, DeclearingPresenceKey, DesignId, dataItemResource.GlobalName));
            expressionResource.Queriables.Set(dataItemResource.GlobalName);
            return expressionResource;
        }

        /// <summary>
        /// 控件表达式资源查询量补充提供器
        /// </summary>
        internal sealed class QueryExpressionResourceProvider : DataMultiItemsToExpressionResourceProvider
        {
            private PresenceKey presenceKey;
            private Comb designId;
            private DataResource dataResource;
            private string queriableSource;

            /// <summary>
            /// 
            /// </summary>
            public QueryExpressionResourceProvider()
            {
            }

            /// <summary>
            /// 控件表达式资源提供器
            /// </summary>
            /// <param name="dataResource"></param>
            /// <param name="presenceKey"></param>
            /// <param name="designId"></param>
            /// <param name="queriableSource"></param>
            public QueryExpressionResourceProvider(DataResource dataResource, PresenceKey presenceKey, Comb designId, string queriableSource)
            {
                this.dataResource = dataResource;
                this.presenceKey = presenceKey;
                this.designId = designId;
                this.queriableSource = queriableSource;
                SetInitialized();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            protected override void InnerInitialize(IRunningContext runningContext)
            {
                base.InnerInitialize(runningContext);

                if (dataResource != null)
                {
                    return;
                }

                Presence precence = presenceKey.Get(runningContext);
                Control root = precence.CreateRoot(runningContext);

                DesigningInformation designingInformation = precence.DesigningLoad(runningContext, root);
                root.InternalInitialize(runningContext);

                // 先设置RunningContext，再获取数据资源
                root.SetDesiningRunningContext(runningContext);
                try
                {
                    DesigningControlInformation dci = designingInformation.Get(designId);
                    dataResource = dci.Control.DataResource;
                }
                finally
                {
                    root.UnsetDesiningRunningContext(GetType().FullName);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override DataResource DataResource
            {
                get { return dataResource; }
            }

            /// <summary>
            /// 
            /// </summary>
            protected override string QueriableSource
            {
                get { return queriableSource; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void PostDeserialize(Kernel kernel, string[] arguments)
            {
                base.PostDeserialize(kernel, arguments);
                presenceKey = kernel.Plain.Deserialize<PresenceKey>(arguments[1]);
                designId = kernel.Plain.Deserialize<Comb>(arguments[2]);
                queriableSource = arguments[3];
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void AppendArguments(Kernel kernel, List<string> arguments)
            {
                base.AppendArguments(kernel, arguments);
                arguments.Add(kernel.Plain.Serialize(presenceKey));
                arguments.Add(Plain.Serialize(designId));
                arguments.Add(queriableSource);
            }
        }

        #endregion

        #region 工具类 - 生成ClientId和UniqueId

        /// <summary>
        /// 生成ClientId
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static string JoinClientId(string parentId, string id)
        {
            return string.Concat(parentId, CLIENT_ID_SPLITTER.ToString(CultureInfo.InvariantCulture), id);
        }

        /// <summary>
        /// 生成UniqueId
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static string JoinUniqueId(string parentId, string id)
        {
            return string.Concat(parentId, UNIQUE_ID_SPLITTER.ToString(CultureInfo.InvariantCulture), id);
        }

        #endregion

        #region 工具类

        #region 设置可见性

        /// <summary>
        /// 设置可见性
        /// </summary>
        /// <param name="value"></param>
        /// <param name="enumerable"></param>
        public static void SetVisible(bool value, IEnumerable<Control> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            foreach(Control control in enumerable)
            {
                control.Visible = value;
            }
        }

        /// <summary>
        /// 设置可见性
        /// </summary>
        /// <param name="value"></param>
        /// <param name="enumerables"></param>
        public static void SetVisible(bool value, params IEnumerable<Control>[] enumerables)
        {
            foreach (IEnumerable<Control> enumerable in enumerables)
            {
                foreach (Control control in enumerable)
                {
                    control.Visible = value;
                }
            }
        }

        #endregion

        #region 组装消息

        /// <summary>
        /// 组装获取表单值失败的异常消息文本
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="valueString"></param>
        /// <returns></returns>
        protected string BuildMsgFailGetPostBackValue<T>(string valueString)
        {
            return $"获取类型{typeof(T)}的表单值出错，名称：{UniqueId}，值：{valueString}";
        }

        /// <summary>
        /// 组装获取表单值失败的异常消息文本
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected string BuildMsgFailGetPostBackValue<T>()
        {
            string valueString = Form.NullableGetString(UniqueId);
            return $"获取类型{typeof(T)}的表单值出错，名称：{UniqueId}，值：{valueString}";
        }

        #endregion

        #region 获取当前控件的根控件

        /// <summary>
        /// 获取当前控件的根控件
        /// </summary>
        /// <param name="current"></param>
        /// <returns></returns>
        public static Control GetRoot(Control current)
        {
            Control control = current;
            while(control != null)
            {
                if (control.Parent == null)
                {
                    return control;
                }
                control = control.Parent;
            }
            return control;
        }

        #endregion

        #endregion

        #region 元模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (!string.IsNullOrEmpty(DesignTitle))
            {
                return $"{DesignTitle}({base.InnerGetDesigningDisplayName(runningContext)})";
            }
            else if (DesignIdIsAssigned && Parent != null)
            {
                return $"{base.InnerGetDesigningDisplayName(runningContext)}({DesignId})";
            }
            else
            {
                return base.InnerGetDesigningDisplayName(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override sealed IMetaModel ParentModel
        {
            get { return declearingPresence ??= (Presence) Parent?.ParentModel; }
        }

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ??= GetOrCreateExpressionResource();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ExpressionResource GetOrCreateExpressionResource()
        {
            ExpressionResource er = new ExpressionResource(base.ExpressionResource);
            er.Providers.Add(new ExpressionResourceProvider(DataResource, DeclearingPresenceKey, DesignId));
            return er;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override sealed SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Presence.Content), DesignId);
        }

        #endregion
    }
}