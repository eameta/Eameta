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

namespace Ea
{
    /// <summary>
    /// 插件特征，在程序集上声明
    /// </summary>
    [AttributeUsage( AttributeTargets.Assembly )]
    public sealed class AddinAttribute : Attribute
    {
        private readonly Comb id;
        private readonly Type loadingPoint;
        private readonly AddinTypes types;
        private readonly ICollection<Comb> dependents;
        private readonly ICollection<string> thirdParties;

        private Comb designForId;
        private string designForString;
        private string title;

        /// <summary>
        /// 插件特征，在程序集上声明
        /// </summary>
        /// <param name="idString"></param>
        /// <param name="loadingPoint"></param>
        /// <param name="types"></param>
        /// <param name="dependents"></param>
        /// <param name="thirdParties"></param>
        public AddinAttribute( string idString, Type loadingPoint, AddinTypes types, string[] dependents, string[] thirdParties )
        {
            id = Plain.DeserializeComb( idString );
            this.loadingPoint = loadingPoint;
            this.types = types;

            if ( dependents == null || dependents.Length == 0 )
            {
                this.dependents = new Comb[0];
            }
            else
            {
                this.dependents = new List<Comb>();
                foreach ( string dependent in dependents )
                {
                    this.dependents.Add(Plain.DeserializeComb( dependent ) );
                }
            }

            this.thirdParties = new List<string>();
            if ( thirdParties != null && thirdParties.Length > 0 )
            {
                foreach ( string thirdParty in thirdParties )
                {
                    this.thirdParties.Add( thirdParty );
                }
            }
            this.thirdParties = ((List<string>) this.thirdParties).AsReadOnly();
        }

        /// <summary>
        /// 插件唯一标识
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 载入点
        /// </summary>
        public Type LoadingPoint
        {
            get { return loadingPoint; }
        }

        /// <summary>
        /// 插件类型
        /// </summary>
        public AddinTypes Types
        {
            get { return types; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Comb> Dependents
        {
            get { return dependents; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> ThirdParties
        {
            get { return thirdParties; }
        }

        /// <summary>
        /// 设计目标插件的Id
        /// </summary>
        public string DesignFor
        {
            set
            {
                designForId = Plain.DeserializeComb(value);
                designForString = value;
            }
            get
            {
                return designForString;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DesignForId
        {
            get { return designForId; }
        }

        /// <summary>
        /// 插件标题
        /// </summary>
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
    }
}