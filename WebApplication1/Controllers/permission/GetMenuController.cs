using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using FreeSql.DataAnnotations;
using FreeSqlHostingUtils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShippingMode.Server.IConfiguration;
using ShippingMode.Server.Models;
using WebApplication1.Background;

namespace Autho.JWT.Controllers
{
    /// <summary>
    /// 菜单获取
    /// </summary>
    [Route("api/permission/[controller]")]
    [ApiController]
    [NoLog]
    public class GetMenuController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUtils _utils;
        private readonly IConfiguration _configuration;
        private readonly IRedisCacheService _redisCache;
        private readonly TimeSpan _cacheTime = TimeSpan.FromDays(2);
        public GetMenuController(IConfiguration configuration, IMapper mapper, IUtils utils, IRedisCacheService redisCache)
        {
            _configuration = configuration;
            _mapper = mapper;
            _utils = utils;
            _redisCache = redisCache;
        }

        [HttpPost]
        //[Authorize("Permission")]
        public GetMenuResponse Post(GetMenuRequest request)
        {
            GetMenuResponse response = new()
            {
                Message = $"",
            };

            try
            {
                string PwdcacheKey = $"{CacheKeys.cachePwdKeyPrefix}{request.Username}";
                string cacheKey = $"{CacheKeys.cacheKeyPrefix}{request.Username}";
                if (!int.TryParse(request.Password.Substring(request.Password.Length - 2), out int day) || day != DateTime.Now.Day)
                {
                    response.Message = "密码错误";
                    response.Result = ResultEnum.No;
                    return response;
                }
                //var Pwd = _redisCache.Get(PwdcacheKey);
                //var cachedMenuList = _redisCache.Get<List<RoleDataTableCommunication>>(cacheKey);
                //if (Pwd != null && Pwd == _utils.GetMD5Str(request.Password.Substring(0, request.Password.Length - 2), request.Password.Substring(0, request.Password.Length - 2)) && cachedMenuList != null)
                //{
                //    return new GetMenuResponse
                //    {
                //        MenuList = cachedMenuList,
                //        Message = "成功",
                //        Result = ResultEnum.Yes,
                //        Token = DateTime.Now.ToString()
                //    };
                //}

                FreeSqlControl freeSqlControl = FreeSqlControl.GetInstance();
                var user = FreeSqlControl.fsql.Select<User>()
                    .Where(u => u.Username == request.Username && u.Password == _utils.GetMD5Str(request.Password.Substring(0, request.Password.Length - 2), request.Password.Substring(0, request.Password.Length - 2)))
                    .First();

                if (user == null)
                {
                    response.Message = "用户不存在或密码错误";
                    response.Result = ResultEnum.No;
                    return response;
                }

                var roleIds = FreeSqlControl.fsql.Select<UserRole>()
                    .Where(ur => ur.UserId == user.Id)
                    .ToList(ur => ur.RoleId);

                if (!roleIds.Any())
                {
                    response.Message = "用户没有分配角色";
                    response.Result = ResultEnum.No;
                    return response;
                }

                var token = GenerateJwtToken(request.Username);

                var menuIds = FreeSqlControl.fsql.Select<RoleMenu>()
                    .Where(rm => roleIds.Contains(rm.RoleId))
                    .ToList(rm => rm.MenuId);

                if (!menuIds.Any())
                {
                    response.Message = "没有找到用户角色的菜单";
                    response.Result = ResultEnum.No;
                    return response;
                }

                if (user != null)
                {
                    _redisCache.Set(PwdcacheKey, _utils.GetMD5Str(request.Password.Substring(0, request.Password.Length - 2), request.Password.Substring(0, request.Password.Length - 2)), _cacheTime);
                }

                var allMenus = FreeSqlControl.fsql.Select<Menu>().OrderBy(o => o.Id).ToList();

                var menuList = allMenus
                    .Where(m => menuIds.Contains(m.Id) && m.ParentId == null)
                    .Select(parent => BuildRoleDataTableTree(parent, allMenus, menuIds))
                    .ToList();

                if (menuList.Count > 0)
                {
                    _redisCache.Set(cacheKey, menuList, _cacheTime);
                }
                response.MenuList = menuList;
                response.Message = $"当前{""}，成功";
                response.Result = ResultEnum.Yes;
                response.Token = DateTime.Now.ToString();
                if (menuList.Count > 0)
                {
                    return response;
                }

                if (request.Username == "miaomiaomiao" && request.Password == "miaomiaomiao")
                {
                    PermissionMock permissionMock = new PermissionMock();
                    GetMenuResponse response1 = permissionMock.GetAllPermission();
                    response1.Message = $"当前{""}，成功";
                    response1.Result = ResultEnum.Yes;
                    response1.Token = DateTime.Now.ToString();
                    return response1;
                }
                if (request.Username == "1" && request.Password == "1")
                {
                    response.MenuList = new List<RoleDataTableCommunication>
                    {
                        new RoleDataTableCommunication
                        {
                            Path="/home",Name ="home", Label ="首页",Icon ="house",Url ="Home",
                        },
                        new RoleDataTableCommunication
                        {
                            Path="/modeling",Name ="modeling", Label ="模板管理",Icon ="video-play",Url ="Modeling",
                        },

                    };
                    response.Message = $"当前{""}，成功";
                    response.Result = ResultEnum.Yes;
                    response.Token = DateTime.Now.ToString();
                    return response;
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"{ex}";
                return response;
            }

        }

        private string GenerateJwtToken(string username)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration.Read("Jwt:Key"));
            var jwtSettings = _configuration.Read("Jwt:Key");
            // 获取用户角色信息（示例）
            var roles = username == "admin" ? new[] { "Admin", "User" } : new[] { "User" };

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 添加角色声明
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(3), // 设置30分钟有效期
                Issuer = _configuration.Read("Jwt:Issuer"),
                Audience = _configuration.Read("Jwt:Audience"),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private RoleDataTableCommunication BuildRoleDataTableTree(Menu currentMenu, List<Menu> allMenus, List<long> menuIds)
        {
            var result = _mapper.Map<RoleDataTableCommunication>(currentMenu);

            var children = allMenus
                    .Where(m => m.ParentId == currentMenu.Id && menuIds.Contains(m.Id))
                    .Select(m => BuildRoleDataTableTree(m, allMenus, menuIds))
                    .ToList();

            result.Children = children.Any() ? children : null;

            return result;
        }

    }


    public class GetMenuRequest : GeneralRequestBase
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class GetMenuResponse : GeneralResponseBase
    {
        public List<RoleDataTableCommunication> MenuList { get; set; }
        public int Length { get; set; }
        public string Token { get; set; }
    }

    public class RoleDataTableCommunication
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Label { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public List<RoleDataTableCommunication> Children { get; set; }
    }

    [Table(Name = "User")]
    public class User : FreeSqlDateArgsBase
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string Password { get; set; }

        [Navigate(nameof(UserRole.UserId))]
        public List<UserRole> UserRoles { get; set; }
    }

    [Table(Name = "Role")]
    public class Role : FreeSqlDateArgsBase
    {
        /// <summary>
        /// // 角色名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 角色描述
        /// </summary>
        public string Description { get; set; }

        [Navigate(nameof(UserRole.RoleId))]
        public List<UserRole> UserRoles { get; set; }

        [Navigate(nameof(RoleMenu.RoleId))]
        public List<RoleMenu> RoleMenus { get; set; }
    }

    [Table(Name = "Menu")]
    public class Menu : FreeSqlDateArgsBase
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Url { get; set; }

        public List<Menu> Children { get; set; }// = new List<Menu>();

        /// <summary>
        /// 父级标记
        /// </summary>
        public int? ParentId { get; set; }

        //[Navigate(nameof(RoleMenu.MenuId))]
        //public List<RoleMenu> RoleMenus { get; set; }
    }

    [Table(Name = "RoleMenu")]
    public class RoleMenu
    {
        public long RoleId { get; set; }
        public long MenuId { get; set; }

        [Navigate(nameof(RoleId))]
        public Role Role { get; set; }

        [Navigate(nameof(MenuId))]
        public Menu Menu { get; set; }
    }

    [Table(Name = "UserRole")]
    public class UserRole
    {
        public long UserId { get; set; }
        public long RoleId { get; set; }

        [Navigate(nameof(UserId))]
        public User User { get; set; }

        [Navigate(nameof(RoleId))]
        public Role Role { get; set; }
    }


    [Index("uk_Username", "Username", true)]
    public class PermissionTable
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public PermissionEnum Permission { get; set; }
        public List<string> RoleNameList { get; set; }
    }

    [Index("uk_Name", "Name", true)]
    public class RoleDataTable : FreeSqlDateArgsBase
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Label { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
    }

    public enum PermissionEnum
    {
        /// <summary>
        /// 超级管理员
        /// </summary>
        SuperAdministrator = 3,
        /// <summary>
        /// 管理员
        /// </summary>
        Administrator = 2,
        /// <summary>
        /// 用户
        /// </summary>
        Customer = 1,
        /// <summary>
        /// 访客
        /// </summary>
        Visitors = 0,
    }
}
