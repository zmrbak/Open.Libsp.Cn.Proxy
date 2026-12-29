# Open.Libsp.Cn.Proxy

## 1. 概述

`Open.Libsp.Cn.Proxy` 是一个基于 .NET 10 的 WebApi 代理服务，用于将 **LSP 开放平台** 的读者信息转换为 **云图（YunTu）读者信息接口格式**，供图书馆现有系统对接使用。

主要能力：

- 提供云图兼容的读者信息查询接口（支持金盘、LSP 两套路由前缀）
- 自动完成 LSP OAuth `access_token` 获取、缓存与失效重试
- 内置内存缓存（5 分钟），减少对 LSP 后端的重复查询，并合并同 key 并发请求
- 统一参数校验、异常处理与返回格式
- 开发环境提供 OpenAPI 文档与 Scalar 交互式界面

技术栈：ASP.NET Core 10、MediatR、AutoMapper、FluentValidation、Scalar.AspNetCore、IMemoryCache；测试使用 xunit.v3 + Microsoft.Testing.Platform。项目按 DDD 分层组织（Domain / Application / Infrastructure / Api）。

NuGet 包版本由解决方案根目录的 `Directory.Packages.props` 统一管理（Central Package Management），各项目 `PackageReference` 只声明包名，不单独指定版本。主要依赖：

| 包 | 版本 | 用途 |
| --- | --- | --- |
| `MediatR` | `15.0.0` | 查询/处理器/管道行为 |
| `AutoMapper` | `17.0.0` | 对象映射 |
| `FluentValidation` / `FluentValidation.DependencyInjectionExtensions` | `12.2.0` | 参数校验 |
| `Microsoft.AspNetCore.OpenApi` | `10.0.16` | OpenAPI 文档 |
| `Scalar.AspNetCore` | `3.6.0` | 开发环境 Scalar 文档界面 |
| `xunit.v3` | `4.0.4` | 单元测试框架 |

### 解决方案结构

```text
Open.Libsp.Cn.Proxy.slnx
├─ src/
│  ├─ Open.Libsp.Cn.Proxy.Domain/          # 领域层（值对象、状态枚举等）
│  ├─ Open.Libsp.Cn.Proxy.Application/     # 应用层（MediatR 查询、DTO、校验、AutoMapper 配置）
│  ├─ Open.Libsp.Cn.Proxy.Infrastructure/  # 基础设施层（LSP 认证/HTTP/网关、云图网关、缓存与映射）
│  └─ Open.Libsp.Cn.Proxy.Api/             # WebApi（控制器、异常处理、配置、Scalar/OpenAPI）
└─ tests/
   └─ Open.Libsp.Cn.Proxy.Tests/           # xunit.v3 单元测试
```

依赖方向：`Api -> Application / Infrastructure -> Domain`；Application 与 Infrastructure 之间无直接依赖。

## 2. 快速开始

### 2.1 环境要求

- 开发：.NET SDK 10.0
- 运行：.NET Runtime 10.0 + ASP.NET Core Runtime 10.0（Linux 部署目标为 `linux-x64`）

### 2.2 配置

配置文件位置：`src/Open.Libsp.Cn.Proxy.Api/appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "OpenLibspCn": {
    "BaseUrl": "https://open.libsp.cn",
    "ClientId": "",
    "ClientSecret": ""
  }
}
```

| 配置项 | 说明 | 默认值 |
| --- | --- | --- |
| `OpenLibspCn:BaseUrl` | LSP 开放平台地址 | `https://open.libsp.cn` |
| `OpenLibspCn:ClientId` | LSP 应用 ClientId | 空 |
| `OpenLibspCn:ClientSecret` | LSP 应用 ClientSecret | 空 |
| `OpenLibspCn:Scope` | OAuth Scope（可选） | `x` |
| `Urls` | 监听地址（生产配置 `appsettings.Production.json` 中为 `http://0.0.0.0:5002`） | 开发默认 `http://localhost:5234` |

建议不要把真实凭据写入受版本控制的 `appsettings.json`，可通过以下方式注入：

- 环境变量（双下划线表示层级）：
  - `OpenLibspCn__ClientId`
  - `OpenLibspCn__ClientSecret`
  - `OpenLibspCn__BaseUrl`
- User Secrets（项目已配置 `UserSecretsId`）：
  ```powershell
  dotnet user-secrets set "OpenLibspCn:ClientId" "你的ClientId" --project src/Open.Libsp.Cn.Proxy.Api
  dotnet user-secrets set "OpenLibspCn:ClientSecret" "你的ClientSecret" --project src/Open.Libsp.Cn.Proxy.Api
  ```

### 2.3 启动

```powershell
# 开发环境（默认 http://localhost:5234，环境变量 ASPNETCORE_ENVIRONMENT=Development）
dotnet run --project src/Open.Libsp.Cn.Proxy.Api
```

Linux 生产发布示例（框架依赖，目标 `linux-x64`，需目标服务器已安装 ASP.NET Core Runtime 10.0）：

```powershell
dotnet publish src/Open.Libsp.Cn.Proxy.Api -c Release -r linux-x64 --self-contained false -o publish
```

> 发布时会自动排除 `*.pdb` 调试符号文件（由 `Api.csproj` 中的 `RemovePdbFromPublish` 目标实现）；本地 `build` / `run` 调试仍会正常生成 PDB。

服务器启动示例：

```bash
ASPNETCORE_ENVIRONMENT=Production dotnet /www/wwwroot/Open.Libsp.Cn.Proxy.Api/Open.Libsp.Cn.Proxy.Api.dll
```

使用 `Production` 环境时，监听地址取自 `appsettings.Production.json`（`http://0.0.0.0:5002`）。

### 2.4 运行测试

```powershell
dotnet test --solution Open.Libsp.Cn.Proxy.slnx
```

> 测试项目使用 `xunit.v3` 与 Microsoft.Testing.Platform，`global.json` 已配置 `test.runner`。

## 3. 接口地址

| 用途 | 路径 | 说明 |
| --- | --- | --- |
| 服务根路径 | `GET /` | 返回服务器当前时间，格式 `yyyy-MM-dd HH:mm:ss zzz`，`text/plain` |
| 健康检查 | `GET /health` | 返回 `{"status":"ok"}` |
| OpenAPI JSON | `GET /openapi/v1.json` | 仅 `Development` 环境启用 |
| Scalar 文档界面 | `GET /scalar/v1` | 仅 `Development` 环境启用 |

云图接口同时注册了以下两个路由前缀，**两者功能完全相同**，按对接方选择：

- `GET /YunTu/v1/JinPan/...`（兼容金盘）
- `GET /YunTu/v1/Libsp/...`（对接超星/LSP）

## 4. 云图读者信息查询接口

### 4.1 按卡号查询读者信息

```http
GET /YunTu/v1/JinPan/CardInfo?cardMac=AAC68DE
GET /YunTu/v1/Libsp/CardInfo?cardMac=0AAC68DE&useCache=true
```

**查询参数**

| 参数 | 类型 | 必填 | 默认值 | 说明 |
| --- | --- | --- | --- | --- |
| `cardMac` | string | 是 | - | 卡号/读者证号，长度 1~64；内部调用 LSP 查询类型 `1`（证号/条码号） |
| `useCache` | bool | 否 | `true` | `true` 优先读取缓存；`false` 跳过缓存读取，直接查询后端并将成功结果写入缓存 |

**卡号规范化规则**

- 先去除首尾空白并转大写；
- 若为不超过 8 位的十六进制（`0-9A-F`），左侧补 `0` 至 8 位（例如 `AAC68DE` → `0AAC68DE`）；
- 不满足十六进制规则时不进行规范化，按去除首尾空白后的原值传给 LSP 查询，缓存 key 也使用该原值。

### 4.2 按读者编号查询读者信息

```http
GET /YunTu/v1/JinPan/ReaderInfo?readerID=202510130308
GET /YunTu/v1/Libsp/ReaderInfo?readerID=202510130308&useCache=false
```

**查询参数**

| 参数 | 类型 | 必填 | 默认值 | 说明 |
| --- | --- | --- | --- | --- |
| `readerID` | string | 是 | - | 读者编号/账号，长度 1~64；内部调用 LSP 查询类型 `2`（账号） |
| `useCache` | bool | 否 | `true` | 同上 |

### 4.3 接口调用示例

```bash
curl "http://localhost:5234/YunTu/v1/JinPan/CardInfo?cardMac=AAC68DE"
curl "http://localhost:5234/YunTu/v1/JinPan/ReaderInfo?readerID=202510130308"
curl "http://localhost:5234/YunTu/v1/JinPan/ReaderInfo?readerID=202510130308&useCache=false"
```

PowerShell：

```powershell
Invoke-RestMethod "http://localhost:5234/YunTu/v1/JinPan/ReaderInfo?readerID=202510130308"
```

### 4.4 响应格式

所有云图接口统一返回以下结构：

```json
{
  "code": 0,
  "msg": "正常",
  "data": {
    "status": 0,
    "reason": "正常(1)",
    "readerID": "202510130308",
    "cardMac": "0AAC68DE",
    "userName": "张三",
    "gender": "男",
    "userClass": "本科生",
    "department": "计算机学院"
  }
}
```

**外层字段**

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `code` | int | 业务码：`status` 为 `0` 或 `2` 时为 `0`；其他读者状态、未查询到或失败时为 `1` 或上游错误码 |
| `msg` | string | 业务提示信息；`code = 0` 时为 `正常`，其余为 `reason` 或错误说明 |
| `data` | object/null | 读者信息；未查询或失败时为 `null` |

**`data` 字段**

| 字段 | 类型 | 说明 | LSP 来源/映射 |
| --- | --- | --- | --- |
| `status` | int | 读者状态码，见下表 | 由 LSP `patronStatus` 映射；`expirationDate` 已过期时覆盖为失效(5) |
| `reason` | string | 状态说明 | 超星状态描述 + 原始 `patronStatus`，如 `冻结(3)`、`失效(1)` |
| `readerID` | string | 读者编号 | 仅取 LSP 返回的 `accountId`（去除首尾空白）；`accountId` 为空时为 `null` |
| `cardMac` | string | 卡号（规范化后的 8 位十六进制） | `userBarcode` 规范化；失败时回退到请求的 `cardMac` |
| `userName` | string | 姓名 | `name` |
| `gender` | string | 性别：`男` / `女` / 原值 / `null` | `0`→男，`1`→女，空→`null`，其他原样返回 |
| `userClass` | string | 读者类别 | `userGroupName` |
| `department` | string | 院系/部门 | `userAttrs.collegeDept` → `userAttrs.department` → `userAttrs.unit` 依次回退 |

**`status` 状态码**

| 值 | 说明 | 来源 |
| --- | --- | --- |
| `0` | 正常 | `patronStatus "1"` |
| `1` | 注销 | `patronStatus "0"` |
| `2` | 停用 | `patronStatus "3"`（超星“冻结”） |
| `3` | 挂失 | `patronStatus "2"` |
| `5` | 失效 | `expirationDate` 已过期 |
| `8` | 其他错误 | 其他 `patronStatus` 值或缺失 |

状态映射规则：

- `status` 按云图协议状态码映射：超星 `patronStatus` `"0"` → 注销(1)、`"1"` → 正常(0)、`"2"` → 挂失(3)、`"3"`（超星“冻结”）→ 停用(2)；其他值或缺失 → 其他错误(8)。
- 若 LSP `expirationDate` 已过期（可解析且早于当前时间），`status` 覆盖为 `5`（失效），优先级高于 `patronStatus` 映射。
- `reason` 使用超星状态描述并附带原始 `patronStatus`，例如 `注销(0)`、`正常(1)`、`挂失(2)`、`冻结(3)`、`失效(1)`；缺失时为 `其他错误(未提供)`，其他未知值为 `其他错误(9)` 形式。
- 当最终 `data.status` 为 `0`（正常）或 `2`（停用/超星冻结）时，外层返回 `code = 0`、`msg = "正常"`；其他状态返回 `code = 1`、`msg = reason`，`data` 仍然返回。

**业务状态示例**

未查询到读者（HTTP 200）：

```json
{
  "code": 1,
  "msg": "未查询到读者信息",
  "data": null
}
```

读者状态为挂失（HTTP 200）：

```json
{
  "code": 1,
  "msg": "挂失(2)",
  "data": {
    "status": 3,
    "reason": "挂失(2)",
    "readerID": "202510130308",
    "cardMac": "0AAC68DE",
    "userName": "张三",
    "gender": "男",
    "userClass": "本科生",
    "department": "计算机学院"
  }
}
```

> 注意：HTTP 200 仅表示请求被正常处理，业务是否成功请同时检查 `code` 与 `data.status`。

## 5. 错误处理

请求参数校验失败、领域规则校验失败或调用 LSP 失败时，统一由异常中间件处理。对于 `/YunTu` 前缀的接口，错误响应体为云图结构：

```json
{
  "code": 400,
  "msg": "参数 readerID 不能为空。",
  "data": null
}
```

| HTTP 状态码 | 场景 | 响应 `code` |
| --- | --- | --- |
| `400` | 参数校验失败（`cardMac`/`readerID` 为空或超过 64 字符）、领域校验失败 | `400` |
| `500` | 未配置 LSP 凭据等内部配置错误 | `500` |
| `502` | 调用 LSP 上游失败（网络错误、上游返回失败等） | 上游错误码，无则为 `502` 或 `1` |

参数校验示例：

```bash
curl -i "http://localhost:5234/YunTu/v1/JinPan/ReaderInfo"
```

## 6. 缓存说明

- 缓存实现：进程内 `IMemoryCache`，**绝对过期时间 5 分钟**。
- 缓存 key：
  - `YunTu:CardInfo:{规范化后的 cardMac}`
  - `YunTu:ReaderInfo:{readerID}`
- 仅缓存 `data != null` 的响应；未查询到读者或失败响应不缓存。
- 默认 `useCache=true`：命中缓存直接返回，不访问 LSP；未命中查询 LSP 并写入缓存。
- `useCache=false`：跳过缓存读取，直接查询 LSP；若查询成功（`data != null`），仍将结果写入/覆盖缓存，从该次请求起重新计算 5 分钟。
- 并发合并：同一缓存 key 的并发未命中请求只会触发一次 LSP 查询，其余请求复用同一次查询结果。
- 缓存保存在单个服务进程内存中，服务重启后清空；多实例部署时各实例缓存互不共享。

## 7. 处理流程

```text
客户端
  └─> YunTuController (GET .../CardInfo | .../ReaderInfo)
        └─> MediatR 发送 Query
              └─> FluentValidation 校验参数（失败抛 ValidationException）
                    └─> CachedYunTuReaderInfoGateway
                          ├─ 读取 IMemoryCache（useCache=true 且命中则直接返回）
                          └─> YunTuReaderInfoGateway
                                └─> LibspReaderInfoGateway
                                      └─> LibspApiClient（自动获取/缓存 OAuth token，401 刷新后重试一次）
                                            └─> LSP /open/fu/userinfo/basicinfo/
                          └─> YunTuReaderMapper 映射为云图响应并写入缓存
        └─> ExceptionHandlingMiddleware 将异常转换为统一 JSON 响应
```

## 8. 配置与部署注意事项

1. `Scalar` 与 OpenAPI 文档只在 `Development` 环境映射；生产环境如需开启，可调整 `Program.cs` 中的环境判断。
2. 生产环境请通过环境变量或密钥管理服务提供 `ClientId`/`ClientSecret`，不要提交到仓库。
3. LSP 的 OAuth token 由 `LibspTokenProvider` 在内存中缓存，调用上游返回 401 时会自动刷新 token 并重试一次。
4. 默认 HttpClient 超时时间为 30 秒。
5. 云图接口错误响应使用云图格式（`code/msg/data`）；非 `/YunTu` 路径的错误响应使用 `LibspResponse` 格式（`success/errCode/message/data`）。
6. 部署服务器需具备 .NET 10 运行时（`Microsoft.NETCore.App` 10.x 与 `Microsoft.AspNetCore.App` 10.x）；项目目标框架为 `net10.0`。
7. `AutoMapper 17.0.0` 与 `MediatR 15.0.0` 为商业许可组件：开发/测试环境可使用并输出无 license 提示，生产环境需配置有效 license。
8. 内存缓存仅限单实例；多实例部署时各进程缓存互不共享。

## 9. 相关文件

| 路径 | 说明 |
| --- | --- |
| `README.md` | 解决方案说明与 WebApi 接口文档 |
| `Directory.Packages.props` | NuGet 包版本统一管理（Central Package Management） |
| `global.json` | 测试运行器配置（Microsoft.Testing.Platform） |
| `src/Open.Libsp.Cn.Proxy.Api/` | WebApi 表现层、启动入口、配置与异常处理 |
| `src/Open.Libsp.Cn.Proxy.Application/` | 云图查询、LSP 读者查询应用服务与 DTO |
| `src/Open.Libsp.Cn.Proxy.Domain/` | 领域值对象（`CardMac`、`ReaderId`、`UserStatus` 等）与规则 |
| `src/Open.Libsp.Cn.Proxy.Infrastructure/` | LSP 网关、Token 认证、云图网关、映射与缓存实现 |
| `tests/Open.Libsp.Cn.Proxy.Tests/` | 领域、应用、基础设施与缓存单元测试 |
| `src/Open.Libsp.Cn.Proxy.Api/Open.Libsp.Cn.Proxy.Api.http` | 接口请求示例 |
