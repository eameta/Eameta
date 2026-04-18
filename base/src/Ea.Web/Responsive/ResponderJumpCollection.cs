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

using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[XmlEnumerable(typeof(ResponderJump), true)]
public sealed class ResponderJumpCollection: AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<ResponderJump>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    internal ResponderJumpCollection(ResponderJumps owner)
    {
        Owner = owner;
    }

    /// <summary>
    /// 
    /// </summary>
    public ResponderJumps Owner
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="controlJump"></param>
    protected override void OnAdded(ResponderJump controlJump)
    {
        base.OnAdded(controlJump);
        controlJump.Parent = Owner;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    public void Initialize(IRunningContext runningContext)
    {
        foreach (ResponderJump controlJump in this)
        {
            controlJump.InitializeInternal(runningContext);
        }
    }
}
