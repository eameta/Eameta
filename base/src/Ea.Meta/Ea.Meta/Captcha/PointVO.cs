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
            return new JsonDictionary()
                .Add("secretKey", secretKey)
                .Add("x", X)
                .Add("y", Y)
                .ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonStr"></param>
        /// <returns></returns>
        public PointVO parse(String jsonStr)
        {
            JsonDictionary json = JsonObject.Deserialize(jsonStr).As<JsonDictionary>();
            X = Convert.ToInt32(Math.Round(decimal.Parse(json.Get<JsonObject>("x").ToString())));
            Y = Convert.ToInt32(Math.Round(decimal.Parse(json.Get<JsonObject>("y").ToString())));
            if (json.Contains("secretKey"))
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
