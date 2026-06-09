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

using Microsoft.VisualBasic;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting;

/// <summary>
/// 
/// </summary>
public sealed class ActionManager
{
    private readonly List<Type> usuals = new List<Type>();
    private readonly Dictionary<Type, bool> asyncs = new();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    private ActionManager(Kernel kernel)
    {
        foreach (Action action in kernel.Extension.CreateInstances<Action>())
        {
            Type actionType = action.GetType();
            if (Util.GetSingleAttribute<UsualMetaModelAttribute>(actionType, false) != null)
            {
                usuals.Add(actionType);
            }

            if (action.IsAsync)
            {
                asyncs[actionType] = true;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public IList<Type> Usuals
    {
        get => usuals.AsReadOnly();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="actionType"></param>
    /// <returns></returns>
    public bool IsUsual(Type actionType)
    {
        ArgumentValidation.CheckNull(nameof(actionType), actionType);
        return usuals.Contains(actionType);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="actionType"></param>
    /// <returns></returns>
    public bool IsAsync(Type actionType)
    {
        ArgumentValidation.CheckNull(nameof(actionType), actionType);
        return asyncs.ContainsKey(actionType);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public static ActionManager GetManager(Kernel kernel)
    {
        ArgumentValidation.CheckNull(nameof(kernel), kernel);
        return kernel.ObjectPool.GetSingleton<ActionManager>(() => new ActionManager(kernel));
    }
}
