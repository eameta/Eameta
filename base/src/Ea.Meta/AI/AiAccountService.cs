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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// 
/// </summary>
[Service(typeof(IAiAccountService), typeof(IAiAccountGroupService), typeof(IEntityService), typeof(IBentityService))]
internal sealed class AiAccountService : AbstractService, IAiAccountService
{
    private Dictionary<Comb, AiAccount> accounts = new Dictionary<Comb, AiAccount>();
    private Dictionary<Comb, List<AiAccount>> groupAccounts = new Dictionary<Comb, List<AiAccount>>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="accountGroup"></param>
    /// <returns></returns>
    public AiAccount GetAccount(IRunningContext runningContext, AiAccountGroup accountGroup)
    {
        ArgumentValidation.CheckNull(nameof(accountGroup), accountGroup);
        if (groupAccounts.TryGetValue(accountGroup.Id, out List<AiAccount> list) && list.Count > 0)
        {
            foreach(AiAccount account in list)
            {
                if (!account.Disabled)
                {
                    return account;
                }
            }
        }
        throw new ValidatingException($"AI账号组{accountGroup.DisplayName.Get(runningContext)}下没有可用的AI账号。");
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string OnStartWithResult(IRunningContext runningContext)
    {
        AiAccountBentitySpec bentitySpec;
        try
        {
            bentitySpec = BentitySpec.Get<AiAccountBentitySpec>(runningContext);
        }
        catch (Exception ex)
        {
            return ex.Message;
        }

        accounts = new Dictionary<Comb, AiAccount>();
        groupAccounts = new Dictionary<Comb, List<AiAccount>>();

        foreach (Edata data in Inquiry.List(runningContext.Actuator<IDao>().CreateCriteria(bentitySpec.EntityName), null))
        {
            AiAccount account = new AiAccount();
            account.Id = data.Id;
            account.Name = data.GetString(bentitySpec.NameBfield.EntityFieldName);
            account.GroupId = data.GetComb(bentitySpec.GroupBfield.EntityFieldName);
            account.Url = data.GetString(bentitySpec.UrlBfield.EntityFieldName);
            account.Model = data.GetString(bentitySpec.ModelBfield.EntityFieldName);
            account.ApiKey = data.GetString(bentitySpec.ApiKeyBfield.EntityFieldName);
            account.Disabled = data.GetBoolean(bentitySpec.DisabledBfield.EntityFieldName);
            AddAccount(account);
        }

        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="account"></param>
    private void AddAccount(AiAccount account)
    {
        accounts[account.Id] = account;
        if (!groupAccounts.TryGetValue(account.GroupId, out List<AiAccount> list))
        {
            list = new List<AiAccount>();
            groupAccounts[account.GroupId] = list;
        }
        list.Add(account);
    }
}
