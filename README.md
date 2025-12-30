# Runin 智能仓储管理系统项目介绍
## 项目概述
这是一个基于ASP.NET Core和Vue 3的智能仓储管理系统（WebApplication1024），专注于自动化仓储物流管理，包含AGV（自动导引车）任务调度、货架管理、用户权限控制等功能模块。

## 技术栈
### 后端技术
- 框架 ：ASP.NET Core
- ORM ：FreeSql
- 数据库 ：PostgreSQL
- 缓存 ：Redis、MemoryCache
- 消息队列 ：RabbitMQ
- 认证授权 ：JWT (JSON Web Token)
- API文档 ：Swagger
### 前端技术
- 框架 ：Vue 3
- UI组件库 ：Element Plus
- 路由 ：Vue Router 4
- 状态管理 ：Pinia
- 国际化 ：Vue I18n
- 图表 ：ECharts
- 富文本编辑器 ：WangEditor
- 构建工具 ：Vite
## 项目架构
项目采用典型的分层架构设计：

1. 前端层 ：ShippingMode.UI - Vue 3单页应用
2. 接口层 ：WebApplication1 - ASP.NET Core Web API
3. 服务层 ：ShippingMode.Server.Service - 核心业务逻辑
4. 模型层 ：ShippingMode.Server.Models - 数据模型和DTO
5. 配置层 ：ShippingMode.Server.Configuration - 配置管理
6. 接口定义层 ：ShippingMode.Server.IService 和 ShippingMode.Server.IConfiguration - 接口抽象
## 核心功能模块
### 1. AGV任务调度系统
- AGVBackgroundService ：后台服务，负责启动和管理多个并行任务（Task1、Task2、Task3）
- 任务管理 ：包含任务提交、取消、查询等功能
- 配置化的任务间隔 ：通过appsettings.json配置不同任务的执行频率
### 2. 仓储管理
- 货架管理 ：RuninShelf表定义了货架的基本信息，包括编码、名称、启用状态、行列数等
- 货架位置管理 ：ShelfLocation表管理货架的具体位置信息
- 物料管理 ：支持不同类型物料（Products、Containers、NotPacked）的管理
### 3. 用户权限系统
- JWT认证 ：基于JSON Web Token的身份认证机制
- 角色权限控制 ：支持Admin和User两种角色的权限区分
- 用户角色管理 ：SysUserInfo、RoleInfo、UserRole等表实现用户-角色-菜单的权限体系
### 4. 数据持久化
- FreeSql ORM ：实现自动建表和数据操作
- 数据库监控 ：对慢SQL进行日志记录
- 仓储模式 ：采用仓储模式封装数据访问逻辑
### 5. 消息处理
- RabbitMQ集成 ：用于异步消息处理
- SN处理队列 ：专用于序列号处理的消息队列
## 数据库设计
主要数据表包括：

- RuninShelf：货架信息表
- ShelfLocation：货架位置表
- Material：物料信息表
- InboundRecord：入库记录表
- OutboundRecord：出库记录表
- ModelingTable：建模相关表
- RoadWay：路径信息表
- RoboticArm：机械臂信息表
- SysUserInfo：系统用户信息表
- RoleInfo：角色信息表
- UserRole：用户角色关联表
- RoleMenu：角色菜单关联表
- MenuInfo：菜单信息表
## API接口
系统提供RESTful API，并通过Swagger生成API文档。主要接口包括：

- 认证授权接口
- 仓储管理接口
- AGV任务管理接口
- 物料管理接口
- 用户权限管理接口
## 部署配置
- CORS配置 ：支持多个前端域名访问
- 数据库连接 ：PostgreSQL连接配置
- Redis配置 ：缓存服务配置
- RabbitMQ配置 ：消息队列配置
- JWT密钥配置 ：认证密钥配置
## 特色功能
1. 自动化任务调度 ：通过后台服务自动执行定时任务
2. 多缓存策略 ：同时支持内存缓存和Redis分布式缓存
3. 完善的日志系统 ：使用log4net进行日志记录
4. 国际化支持 ：前端集成Vue I18n支持多语言
5. 响应式布局 ：基于Element Plus的响应式UI设计
## 开发环境
- 后端：Visual Studio 或 .NET CLI
- 前端：VS Code + Vite 开发服务器
- 数据库：PostgreSQL
- 缓存：Redis
- 消息队列：RabbitMQ