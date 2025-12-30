using Autho.JWT.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Autho.JWT.Controllers
{
    class PermissionMock
    {
        public PermissionMock()
        {

        }
        public GetMenuResponse GetAllPermission()
        {
            GetMenuResponse response = new GetMenuResponse();
            response.MenuList = new List<RoleDataTableCommunication>
                {
                    new RoleDataTableCommunication
                    {
                        Path="/home",Name ="home", Label ="首页",Icon ="house",Url ="Home",
                    },
                      new RoleDataTableCommunication
                    {
                        Path="/movement",Name ="movement", Label ="运行监控",Icon ="Bicycle",Url ="Movement",
                    },
                    new RoleDataTableCommunication
                    {
                        Path="/feedPush",Name ="feedPush", Label ="投料推送",Icon ="SetUp",Url ="FeedPush",
                    },
                    new RoleDataTableCommunication
                    {
                        Path="/imageUpload",Name ="imageUpload", Label ="图片上传",Icon ="Crop",Url ="ImageUpload",
                    },
                     new RoleDataTableCommunication
                    {
                        Path="/shelvesPush",Name ="shelvesPush", Label ="外箱挑料",Icon ="Grid",Url ="ShelvesPush",
                    },
                      new RoleDataTableCommunication
                    {
                        Path="/packingListPush",Name ="packingListPush", Label ="人工推送",Icon ="Printer",Url ="PackingListPush",
                    },
                    new RoleDataTableCommunication
                    {
                        Path="/modeling",Name ="modeling", Label ="箱体建模",Icon ="SwitchFilled",Url ="Modeling",
                    },
                    new RoleDataTableCommunication
                    {
                        Path="/log4NetTable",Name ="log4NetTable", Label ="接口日志",Icon ="Aim",Url ="Log4NetTable",
                    },

                    new RoleDataTableCommunication
                    {
                        Path="otherMessage", Label ="数据管理",Icon ="MessageBox", Children =new List<RoleDataTableCommunication>
                        {
                             new RoleDataTableCommunication
                            {
                                Path="/modelingTable",Name ="modelingTable", Label ="建模表",Icon ="Document",Url ="ModelingTable",
                            },
                            new RoleDataTableCommunication
                            {
                                Path="/modelingLableTable",Name ="modelingLableTable", Label ="建模标签表",Icon ="Document",Url ="ModelingLableTable",
                            },
                            new RoleDataTableCommunication
                            {
                                Path="/qtModel",Name ="qtModel", Label ="建模型号表",Icon ="Document",Url ="QtModel",
                            },
                            new RoleDataTableCommunication
                            {
                                Path="/modelItem",Name ="modelItem", Label ="建模接口表",Icon ="Document",Url ="ModelItem",
                            },
                            new RoleDataTableCommunication
                            {
                                Path="/orderTable",Name ="orderTable", Label ="顺序表",Icon ="Document",Url ="OrderTable",
                            },
                        }
                    },
                };


            return response;
        }

    }

}
