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

using Ea.Json;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public class PointVO
    {
        private String secretKey;
        public int x;
        public int y;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="secretKey"></param>
        public PointVO(int x, int y, String secretKey)
        {
            this.secretKey = secretKey;
            this.x = x;
            this.y = y;
        }

        /// <summary>
        /// 
        /// </summary>
        public PointVO()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public PointVO(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SecretKey
        {
            get { return secretKey; }
            set { secretKey = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int X
        {
            get { return x; }
            set { x = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public String toJsonString()
        {
            return new JsonObject()
                .AddValue("secretKey", secretKey)
                .AddValue("x", X)
                .AddValue("y", Y)
                .ToJsonString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonStr"></param>
        /// <returns></returns>
        public PointVO parse(String jsonStr)
        {
            JsonObject json = JsonNode.Parse(jsonStr).AsObject();
            X = Convert.ToInt32(Math.Round(decimal.Parse(json.Get<JsonNode>("x").ToJsonString())));
            Y = Convert.ToInt32(Math.Round(decimal.Parse(json.Get<JsonNode>("y").ToJsonString())));
            if (json.ContainsKey("secretKey"))
            {
                SecretKey = json.GetValue<string>("secretKey");
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (Equals(this, obj))
            {
                return true;
            }

            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            PointVO pointVO = (PointVO)obj;
            return x == pointVO.x && y == pointVO.y && secretKey == pointVO.secretKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return secretKey.GetHashCode() ^ x.GetHashCode() ^ y.GetHashCode();
        }
    }
}
