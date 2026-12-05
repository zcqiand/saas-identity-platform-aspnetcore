# CHANGELOG — saas-identity-platform-aspnetcore

格式参照 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)。


## [Unreleased]
- fix(tenant): tenant status 读写两侧两态正典 **1=active / 0=suspended**（2026-12-05 人裁，
  全家族 tenant status 两态收敛批；弃 1/2 制）。`StatusEnumMaps.ToDbTenantStatus` 写侧
  Suspended 2→0（读侧 `MapTenantStatus` 本就非 1 即 suspended，行为不变仅注记转正）；
  `AdminTenantsController.ToDto` 注记两态正典化；`PartialUpdateSemanticsTests` 构造行
  suspended 载荷 2→0。新增 `TenantStatusTwoStateTests`：读侧/写侧映射两态断言 +
  PATCH suspended↔active DB 往返断言（InMemory 构造行承载，不依赖重浇；重浇前存量
  2/3 老行读 suspended，两态语义下正确）。兄弟仓同步清单：nextjs / rails / laravel /
  springboot / fastapi / shared（同批各自两态收敛，见各仓 CHANGELOG）。

- chore(gen-shared 2026-12-02)：marker 刷至 shared 5012195（REQ-2026-038 契约补登消费侧对齐）。**NSwag 匿名响应类型编号整体 +1 平移**（新 op 插入把 Response3~6 挤到 Response4~7，语义不变）——4 个手写 Implementation 控制器签名随批平移（OAuth Authorize→Response4 / ApplicationsGet→Response5 / MembersGet→Response6 / RolesGet→Response7，8 处机械替换）；生成面新增 AdminUsersController/Response7 等产物（服务端未实现 GET /admin/users，live CT admin-users 断言对其红=既定同步欠账状态）。family marker 收敛批成员（nextjs 主批同节奏）。

- chore(env): .env.test PG_DATABASE / DATABASE_URL / DATABASE_NAME saas_dev→saas_test
  （2026-11-25 人批立项，saas_dev 空库二度事件防复发②——测试态永不指 _dev；
  既有 PG 真库测试本就连 saas_test，此改令 env 声明与实际一致）。key 集合不变，
  L0.5 键集门不受影响。兄弟仓同步清单：shared（seed-db CLI _dev 护栏 + 同改）/
  springboot（同改）。

- chore(rename): 系统显示名统一（suite 全家族批）——「实验室管理系统」→「建筑工程实验室管理系统」；「身份平台」名称位（标题/品牌/包描述/UI 标签）→「SaaS 多租户多应用身份平台」，行文短称保留。同批兄弟仓同节奏提交。

## [0.3.29] — 2026-09-04

- 测试体系改造（v0.2.26 lab-aspnetcore Kw 翻译事故的同族预防）：
  - 新增 `MeMenusPgTest`：M09.F03 my-menus 查询链（membership.roleIds uuid[] →
    grants Contains → 菜单树父链补全 → apps JOIN）跑 saas_test 真 PG，
    硬依赖连不上即败不 skip；InMemory 版保留作快速路径。
  - 新增 `TestDb` 基建：dataSource builder 镜像 Program.cs
    （EnableDynamicJson + MapEnum 全套）——测试链单独配置 = 组合根盲区。
- fix(db): `membership_status` native enum 缺 HasConversion/MapEnum —— 真库测试
  首跑抓出 42804 潜伏 bug（当前代码只读 memberships 未触发；写路径一旦上线即炸）。
  新增 `MembershipStatusPg` + AppDbContext converter + Program.cs/TestDb MapEnum。
- ci.yml：L4 过滤 `Category!=RealDb`（CI=翻译性 / gate=真库分层，
  lab-aspnetcore v0.2.27 同款）。

## [0.2.2] — 2026-08-27

- 初始化台账：ASP.NET Core 8 后端。历史变更见 git log 与 `.state/session.json`。
