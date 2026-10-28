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
using System.Collections;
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
    public class RequestModel
    {
        private static readonly long serialVersionUID = -5800786065305114784L;

        /**当前请求接口路径 /business/accessUser/login */
        private String servletPath;

        /** {"reqData":{"password":"*****","userName":"admin"},"sign":"a304a7f296f565b6d2009797f68180f0","time":"1542456453355","token":""} */
        private String requestString;

        /** {"password":"****","userName":"admin"} */
        private Hashtable reqData;

        private String token;

        private long userId;

        private String userName;

        private List<long> projectList;

        //拥有哪些分组
        private List<long> groupIdList;

        private String target;

        private String sign;

        private String time;

        private String sourceIP;

        /**
         * 校验自身参数合法性
         * @return
         */
        public bool isVaildateRequest()
        {
            if (string.IsNullOrWhiteSpace(sign) || string.IsNullOrWhiteSpace(time))
            {
                return false;
            }
            return true;
        }

        public String getServletPath()
        {
            return servletPath;
        }

        public void setServletPath(String servletPath)
        {
            this.servletPath = servletPath;
        }

        public String getToken()
        {
            return token;
        }

        public void setToken(String token)
        {
            this.token = token;
        }

        public long getUserId()
        {
            return userId;
        }

        public void setUserId(long userId)
        {
            this.userId = userId;
        }

        public String getUserName()
        {
            return userName;
        }

        public void setUserName(String userName)
        {
            this.userName = userName;
        }

        public static long getSerialVersionUID()
        {
            return serialVersionUID;
        }

        public List<long> getProjectList()
        {
            return projectList;
        }

        public void setProjectList(List<long> projectList)
        {
            this.projectList = projectList;
        }

        public List<long> getGroupIdList()
        {
            return groupIdList;
        }

        public void setGroupIdList(List<long> groupIdList)
        {
            this.groupIdList = groupIdList;
        }

        public String getSign()
        {
            return sign;
        }

        public void setSign(String sign)
        {
            this.sign = sign;
        }

        public String getTime()
        {
            return time;
        }

        public void setTime(String time)
        {
            this.time = time;
        }

        public String getSourceIP()
        {
            return sourceIP;
        }

        public void setSourceIP(String sourceIP)
        {
            this.sourceIP = sourceIP;
        }

        public String getRequestString()
        {
            return requestString;
        }

        public void setRequestString(String requestString)
        {
            this.requestString = requestString;
        }

        public Hashtable getReqData()
        {
            return reqData;
        }

        public void setReqData(Hashtable reqData)
        {
            this.reqData = reqData;
        }

        public String getTarget()
        {
            return target;
        }

        public void setTarget(String target)
        {
            this.target = target;
        }
    }
}
