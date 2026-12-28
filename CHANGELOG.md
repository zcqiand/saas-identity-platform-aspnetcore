# CHANGELOG — saas-identity-platform-aspnetcore

格式参照 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)。


## [Unreleased]
- chore(gen-shared): marker 刷至 shared ff07347（2026-12-28 CT SSOT §3 staleness 收账）——本批 shared i18n 种子 B 案推进的机械连带，gen 复跑生成物零 diff，仅补 marker 同步账。
- chore(gen-shared): marker 刷至 shared 47ad8c1（2026-12-22 CT SSOT §3 staleness 零 diff 收账批）——invitations 死模型清理镜像已随 0aa9bf7 回放波在库，gen 复跑生成物零 diff（NSwag 全链复跑），仅补 marker 同步账。本仓门 2026-12-22 收工 --all run3 轮 rc=0（树字节不变）。
- docs(env): **`.env.example` DATABASE_URL 改 Npgsql keyword 形（2026-12-17，挂账 5.146③）**——原模板文档为 `postgresql://` URI 形，Npgsql 不解析（URI 进程序启动即吊死）；本仓 ci.yml 起服步 keyword 覆写已在案（run be95d85 批），模板口径随 keyword 形修正 + 须 keyword 形注释钉死。lab-management-system-aspnetcore 同款模板本就 keyword 形无需改。
- ci(contract-baseline): **contract-baseline job 接线——本仓 vs nextjs 基准比对双闸
  （REQ-2026-046，2026-12-15 人裁）**——job 形状照 saas-fastapi 正典镜像（ephemeral PG
  saas_p2_test + sibling clone shared/nextjs/contract-test + shared migrate/seed +
  nextjs :5101 + 本仓 :5104 双起服 + CT 全量 `CONTRACT_TARGETS=nextjs,aspnetcore`）；
  deploy.needs 扩双闸 `[test, contract-baseline]`；本仓指纹：Npgsql 只认 keyword 形式
  连接串，起服步 step 级覆盖 DATABASE_URL（job 级 URI 形式留 nextjs/CT 用）；
  本地盘点 214/214 全绿（2026-12-17 Task 14）。
- docs(tree)+test: **M00.F02.I06/I07 废弃镜像落盘 + 错锚清理（2026-12-08 人裁①，
  用户令「改成已废弃并清理相关内容」）**——function-tree.md 两行原位翻转镜像
  shared 正典（~~划线+已废弃注记+状态已废弃，tree_change --approve 令牌正门，
  sha 707b8a310975146a 写后焚账，提案归档 tree-change.applied.json）；
  TenantMembersControllerTests RolesPut 错锚 M00.F02.I07→M01.F02.I01（本测试
  实为角色全量覆盖=分配角色，旧锚系错挂；trace_cmd 重产 93 测试 I07 清零）；
  flow-function-map.md M01.F01.I02 行 INVITED 并存注记更新为已退役指引。
  部署注记：v0.3.40-20261208 已上线（鉴权根修+①③回放，prod 匿名 admin 401
  +CORS saas-angular 回显实测），树文落盘晚于 tag（下一 tag 随带）。
- refactor(contract 回放 2026-12-08 人裁①③批)：**invitations 退役 + oauth authorize
  scope 必填**，shared 0aa9bf7（Phase A）回放本仓。
  ①shared op `POST /tenants/{tenantId}/members/invitations`（M00.F02.I06）移除
  （nextjs 缺失 405 阻塞 flutter，人裁按退役处理；树 I06/I07 已废弃）——regen 后
  Generated `TenantMembersController` 无 Invitations 抽象、`Body3.cs` 重编号
  （原 Body4 email/mobile/status body 前移）；手写侧删 Invitations override /
  ToNestedView / DtoNestedMemberView·DtoTenantMember·DtoSysUser 别名（I42 嵌套
  view 仅 invitations 消费），`Status` 签名随 Body3；测试删 Invitations 嵌套
  view 用例、Status 用例 Body4→Body3。②shared `AuthorizeCodeRequest.scope`
  optional→required（`@minLength(1)`）——regen 后 NSwag 产 `[Required] public
  string Scope`，ModelStateValidationFilter 缺 scope → 400 INVALID_REQUEST（与
  老路径行为等价：缺 scope 曾 `?? ""` → INVALID_SCOPE 400，外部形状不变）；
  新增回归锁 `OauthAuthorize_missingScope_returns400InvalidRequest`（契约约束
  回归锁，5.13 先例；修复前该路径已 400，非 TDD 红面）。兄弟仓同步清单（同批
  回放）：shared（主批）/ nextjs（零改动）/ rails / laravel / fastapi / kotlin /
  springboot / contract-test / flutter（codegen + 邀请 UI 移除）；go / django
  探明零改动。
- fix(security): **admin 面匿名可达缺陷根修（2026-12-07 prod 实测定性）**——匿名 GET
  `/api/v1/admin/tenants` 曾 200 真实租户数据、匿名 POST 空 body 400 穿透到 handler
  （MalformedBodyFilter），而 nextjs/springboot/rails/fastapi/laravel/go 五 peer 同端点
  无凭据全 401。根因：Program.cs 管道 UseAuthentication/UseAuthorization 在但无任何
  [Authorize]/FallbackPolicy，三控制器零鉴权检查，SaasSessionMiddleware 只注入 Items 不拦。
  修法：`AdminTenantsController`（5 op）/ `AdminClientsController`（6 op）/
  `ClientMenusController`（7 op）补 `[Authorize]`（实现类属性级，Generated 产物零触碰）；
  JwtBearer `Events.OnChallenge` 统一写仓内既有 UNAUTHORIZED 形状 `{ code, message }`
  （与 UseExceptionHandler 的 UnauthorizedAccessException 分支 / nextjs
  `tenantGuardErrorToResponse` 同构），匿名/坏 token 一律 401。公开面不动：/health、/
  →swagger、/swagger、auth/login、auth/logout、oauth/authorize、oauth/token（自管
  session/bearer 语义）、GET `/api/v1/clients/{clientId}`（M04.F01 公共读侧设计免鉴权）；
  已自守面不动：me/*（自带 401 throw）、tenants/{tenantId}/*（TenantGuard 缺 claim
  throw → 401）。TDD：新增 `AdminSurfaceAuthTests` 12 例（7 红先证 200/400/404 穿透，
  修复后 12/12 绿；L4 门红证 `.state/red.json` levels=[L4] 在案）。**契约面注意**：
  shared OpenAPI/tsp 对全部 op **未声明 security/401**（修后 live 复核待做）——本修复按
  peer 事实契约对齐，契约补声明（admin 面 + client-menus 面 op 级 401 响应）交人裁另批，
  本仓未动 shared。CT 对照：contract-test 对 admin 面**无匿名 401 断言**（admin-tenants
  等测试全程 alice Bearer，故缺陷期 CT 长期绿）；新增匿名 401 断言提案已列批报告未提交。
- chore(cors): deploy 脚本 + `.env.example` 补 saas-angular origin（X15 进 deploy 链
  前置件，写法照抄 nextjs 仓正典）——deploy/saas-identity-platform-aspnetcore.sh 三处
  （bootstrap printf 初值 / append_if_missing 缺省值 / origin 级 reconcile loop）与
  `.env.example` dev 表补 prod origin `https://saas-angular.xiangru.uk` /
  dev origin `http://localhost:5112`。存量 env-file 老白名单由 reconcile loop 自愈补齐。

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
