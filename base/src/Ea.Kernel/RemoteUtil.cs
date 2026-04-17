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
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using Ea.Properties;
using Ea.Remoting;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class RemoteUtil
    {
        /// <summary>
        /// 建立远程对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <remarks>
        /// <para>RemotingException 地址和端口都存在，但无法进行沟通（可能该端口并不是远程对象端口）。</para>
        /// <para>SocketException 通信错误。</para>
        /// <list type="">
        /// <item>TimeOut 10060 地址不存在或端口被防火墙阻挡。</item>
        /// <item>ConnectionRefused 10061 地址存在，但端口不存在。</item>
        /// <item>ConnectionReset 10054 地址存在，连接被远程主机强迫关闭（端口是其它类型的端口）。</item>
        /// </list>
        /// </remarks>
        public static T Create<T>() where T : MarshalByRefObject, IRemotable, new()
        {
            T remotable = new T();
            Check(remotable);
            return remotable;
        }

        /// <summary>
        /// 建立远程对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="maxRetry">重试次数</param>
        /// <param name="sleepMilliseconds">每次重试前延时</param>
        /// <returns></returns>
        public static T Create<T>(int maxRetry, int sleepMilliseconds) where T : MarshalByRefObject, IRemotable, new()
        {
            int retryCount = 0;
            do
            {
                retryCount++;

                try
                {
                    T remotable = new T();
                    Check(remotable);
                    return remotable;
                }
                catch (SocketException ex)
                {
                    // 非连接超时类错误，不重试
                    if (ex.SocketErrorCode != SocketError.TimedOut)
                    {
                        throw;
                    }

                    // 超过最大重试次数
                    if (retryCount > maxRetry)
                    {
                        throw;
                    }

                    // 连接超时，可能是网络故障，延时一会儿后重试
                    Thread.Sleep(sleepMilliseconds);
                }
            } while (true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="remotable"></param>
        private static void Check<T>(T remotable) where T : MarshalByRefObject, IRemotable, new()
        {
            string remotableFeature = remotable.GetFeature();
            string clientFeature = GetFeature(remotable.GetType());
            if (remotableFeature != clientFeature)
            {
                return;
            }

            // 特征相同，可能并不是远程对象
            throw new RemoteException(Formatter.String(Resources.Ex_Ea_RemoteUtil_NotRemotableObject, remotable.GetType()));
        }

        /// <summary>
        /// 获取类型的特征码，可以获取类型的客户端特征与服务器端特征进行对比，如果一致则可能对象不是远程对象
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetFeature(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            return Thread.CurrentThread.ManagedThreadId
                     + Environment.NewLine + System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName
                     + Environment.NewLine + type.Assembly.Location
                     + Environment.NewLine + Environment.MachineName
                     + Environment.NewLine + Environment.OSVersion;
        }
    }
}
