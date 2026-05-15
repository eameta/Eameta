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

using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("5a73a003-ea67-4f5c-b090-f4f08fee0bd3")] //03a0735a67ea5c4fb090f4f08fee0bd3
public sealed class AiNormalActivity: AiActivity
{
    private TextBuilding userInput;

    /// <summary>
    /// 温度（取值范围0.0-2.0）低值确定性高，生成的文本更稳定；高值随机性增加，生成的文本更丰富多样，但可能不太连贯。
    /// </summary>
    [XmlIgnoreValue(0.0d)]
    public double Temperature
    {
        get; set;
    } = 0.0d;

    /// <summary>
    /// 核采样（0.0-1.0），低值 (如 0.1): 只保留少数几个最高概率的词，输出非常保守和确定；高值 (如 0.9-1.0): 保留更多候选词，包括一些概率较低的词，从而增加了输出的多样性和创造性。
    /// </summary>
    [XmlIgnoreValue(0.0d)]
    public double TopP
    {
        get; set;
    } = 0.0d;

    /// <summary>
    /// 最大生成长度
    /// </summary>
    [XmlIgnoreValue(0)]
    public int MaxNewTokens
    {
        get;
        set;
    }

    /// <summary>
    /// 停止词
    /// </summary>
    public string Stop
    {
        get; set;
    }

    /// <summary>
    /// 重试次数
    /// </summary>
    [XmlIgnoreValue(3)]
    public int RetryCount
    {
        get; set;
    } = 3;

    #region 用户输入

    /// <summary>
    /// 用户输入
    /// </summary>
    public TextBuilding UserInput
    {
        get => userInput ?? SetUserInput(new TextBuilding());
        set => SetUserInput(value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private TextBuilding SetUserInput(TextBuilding value)
    {
        userInput = value;
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(UserInput);
        }
        return userInput;
    }

    #endregion
}
