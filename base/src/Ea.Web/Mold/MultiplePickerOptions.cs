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
using Ea.Web.Mold.Data;
using Ea.Web.Mold.Entitic;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 多选列表选项信息
    /// </summary>
    [GuidAttribute("37f19303-4e40-408f-b15d-6440ea3a3b8c")] //0393f137404e8f40b15d6440ea3a3b8c
    public sealed class MultiplePickerOptions
    {
        /// <summary>
        /// 正在编辑或查询的表（可以为空）
        /// </summary>
        internal const string PARAM_HOST_ENTITY = "host_entity";
        /// <summary>
        /// 正在编辑或查询的字段（可以为空）
        /// </summary>
        internal const string PARAM_HOST_BFIELD = "host_bfield";
        /// <summary>
        /// 正在编辑的数据Id
        /// </summary>
        internal const string PARAM_HOST_DATA_ID = "host_data_id";

        /// <summary>
        /// 选取回调函数名（Javascript）
        /// </summary>
        internal const string PARAM_PICKER = "picker";
        /// <summary>
        /// 补充参数，扩展用
        /// </summary>
        internal const string PARAM_ARG = "arg";
        /// <summary>
        /// 引用目标表（可能是一个或多个，引用单表时可以不指定）
        /// </summary>
        internal const string PARAM_TARGET_ENTITY = "target_entity";
        /// <summary>
        /// 默认目标表（指明引用多表默认打开的标签）
        /// </summary>
        internal const string PARAM_INITIAL_TARGET = "initial_target";
        /// <summary>
        /// 查询项（可用于对目标表的筛选）
        /// </summary>
        internal const string PARAM_QUERY_ITEM = "query_item";
        /// <summary>
        /// 目标表筛选条件
        /// </summary>
        internal const string PARAM_TARGET_CONDITION = "tc";

        /// <summary>
        /// 单选列表选项信息
        /// </summary>
        /// <param name="picker"></param>
        /// <param name="arg"></param>
        /// <param name="root"></param>
        public MultiplePickerOptions(string picker, string arg, Control root)
        {
            ClientSelector = Control.JoinClientId(root.ClientId, "a");
            CheckBoxName = Control.JoinUniqueId(root.UniqueId, "a");
            Picker = picker;
            Arg = arg;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Picker
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Arg
        {
            get;
            private set;
        }

        /// <summary>
        /// 客户端选择器名称
        /// </summary>
        public string ClientSelector
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CheckBoxName
        {
            get;
            private set;
        }

        /// <summary>
        /// 初始目标表（用于引用多表单选的情况）
        /// </summary>
        public int InitialTargetEntitySn
        {
            get;
            set;
        }

        #region 引用单表或单表单选页

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, AbstractSiciteBfield bfield)
        {
            if (SiciteBfieldPickerPopup.HasResponder(runningContext, bfield))
            {
                return true;
            }

            if (Ea.Web.Mold.Entitic.SiciteSinglePickerPopup.HasResponder(runningContext, bfield.EntitySicite.TargetEntityName))
            {
                return true;
            }

            return Ea.Web.Mold.Data.SiciteSinglePickerPopup.HasResponder(runningContext, bfield.EntitySicite.TargetEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, AbstractSiciteBfield bfield, out Responder responder)
        {
            // 根据字段获取
            if (SiciteBfieldPickerPopup.TryGetResponder(runningContext, bfield, out responder))
            {
                return true;
            }

            // 根据表单获取
            if (Ea.Web.Mold.Entitic.SiciteSinglePickerPopup.TryGetResponder(runningContext, bfield.EntitySicite.TargetEntityName, out responder))
            {
                return true;
            }

            // 通用方式
            return Ea.Web.Mold.Data.SiciteSinglePickerPopup.TryGetResponder(runningContext, bfield.EntitySicite.TargetEntityName, out responder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetEntityName"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, string targetEntityName, out Responder responder)
        {
            // 根据表单获取
            if (Ea.Web.Mold.Entitic.SiciteSinglePickerPopup.TryGetResponder(runningContext, targetEntityName, out responder))
            {
                return true;
            }

            // 通用方式
            return Ea.Web.Mold.Data.SiciteSinglePickerPopup.TryGetResponder(runningContext, targetEntityName, out responder);
        }

        #endregion

        #region 引用多表或多表单选页

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, AbstractBiciteBfield bfield)
        {
            if (BiciteBfieldPickerPopup.HasResponder(runningContext, bfield))
            {
                return true;
            }

            return BiciteSinglePickerPopup.HasResponder(runningContext, bfield);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, AbstractBiciteBfield bfield, out Responder responder)
        {
            // 根据字段获取
            if (BiciteBfieldPickerPopup.TryGetResponder(runningContext, bfield, out responder))
            {
                return true;
            }

            // 通用方式
            return BiciteSinglePickerPopup.TryGetResponder(runningContext, bfield, out responder);
        }

        #endregion

        #region 多选引用单表页面

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, MultiSiciteBfield bfield)
        {
            if (MultiSiciteBfieldPickerPopup.HasResponder(runningContext, bfield))
            {
                return true;
            }

            string targetEntityName = bfield.SiciteBfield.TargetBentity.EntityName;
            if (Ea.Web.Mold.Entitic.SiciteMultiplePickerPopup.HasResponder(runningContext, targetEntityName))
            {
                return true;
            }

            return Ea.Web.Mold.Data.SiciteMultiplePickerPopup.HasResponder(runningContext, targetEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, MultiSiciteBfield bfield, out Responder responder)
        {
            // 根据字段获取
            if (MultiSiciteBfieldPickerPopup.TryGetResponder(runningContext, bfield, out responder))
            {
                return true;
            }

            string targetEntityName = bfield.SiciteBfield.TargetBentity.EntityName;

            // 根据表单获取
            if (Ea.Web.Mold.Entitic.SiciteMultiplePickerPopup.TryGetResponder(runningContext, targetEntityName, out responder))
            {
                return true;
            }

            // 通用方式
            return Ea.Web.Mold.Data.SiciteMultiplePickerPopup.TryGetResponder(runningContext, targetEntityName, out responder);
        }

        #endregion

    }
}
