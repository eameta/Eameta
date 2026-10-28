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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication;

/// <summary>
/// 
/// </summary>
public sealed class ClientManager
{
    private readonly Dictionary<string, IClient> keyClients = new Dictionary<string, IClient>();
    private readonly Dictionary<Type, IClient> typeClients = new Dictionary<Type, IClient>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    private ClientManager(Kernel kernel)
    {
        foreach (IClient client in kernel.Extension.CreateInstances<IClient>())
        {
            keyClients.Add(client.Key, client);
            typeClients.Add(client.GetType(), client);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public IClient Get(string key)
    {
        return keyClients[key];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T Get<T>() where T: IClient
    {
        return (T)typeClients[typeof(T)];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public static ClientManager GetInstance(Kernel kernel)
    {
        ArgumentValidation.CheckNull(nameof(kernel), kernel);
        return kernel.ObjectPool.GetSingleton<ClientManager>(() => new ClientManager(kernel));
    }
}
