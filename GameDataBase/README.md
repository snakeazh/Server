# GameDataBase 使用说明

本项目（`GameDataBase`）是游戏服务器的数据库访问层，当前阶段只包含 **账号表**（`account`），并提供：

- `GameDbContext`（EF Core）
- `InitialAccounts` 迁移（自动建表）
- `IAccountRepository`（按 `platform + platformUid` 查询/创建）
- 通过 `Database:AutoMigrate` 可在服务启动时自动执行迁移

---

## 1. Docker 启动 PostgreSQL

仓库根目录已有 `docker-compose.yml`（包含 `postgres` + `redis`）。在 `Server` 目录下执行：

```powershell
docker compose up -d
docker compose ps
```

默认数据库参数（见 `docker-compose.yml`）：

- DB: `cardwar`
- User: `postgres`
- Password: `postgres`
- Port: `5432`

如果你遇到类似下面的错误：

- `failed to connect to the docker API at npipe:////./pipe/dockerDesktopLinuxEngine ...`

说明 **Docker Desktop 的 Linux 引擎未运行**。先启动 Docker Desktop，并切换到 **Linux containers** 后再执行 `docker compose up -d`。

---

## 2. GameServer 配置（appsettings.json）

在 `GameServer/appsettings.json` 增加/修改：

```json
{
  "Database": {
    "Enabled": true,
    "ConnectionString": "Host=127.0.0.1;Port=5432;Database=cardwar;Username=postgres;Password=postgres",
    "AutoMigrate": true
  }
}
```

说明：

- `Enabled=true` 才会注册 `GameDbContext` 与仓储。
- `AutoMigrate=true` 会在服务启动时执行 `db.Database.Migrate()` 自动建表/升级表结构。

> 如果未来 `GameServer` 也放进 `docker compose`，连接串主机名要改成服务名：`Host=postgres`。

---

## 3. 迁移（Migrations）

### 3.1 已有迁移

当前已包含初始迁移：

- `GameDataBase/Migrations/*_InitialAccounts.cs`

它会创建表 `account` 与唯一索引 `(platform, platform_uid)`。

### 3.2 生成新迁移

仓库根目录使用本地工具运行（已安装 `dotnet-ef`）：

```powershell
dotnet tool run dotnet-ef migrations add <Name> --project "GameDataBase/GameDataBase.csproj" --output-dir "Migrations"
```

> 说明：`GameDataBase` 内包含 `DesignTime/GameDbContextFactory.cs`，用于让 EF Core Tools 在设计时创建 `DbContext`。
> 如需指定连接串，可设置环境变量 `GAME_DB_CONNECTION`。

---

## 4. 代码接入方式

### 4.1 DI 注册

`GameServer/Program.cs` 已调用：

- `builder.Services.AddGameDataBase(builder.Configuration);`

对应实现见：

- `GameDataBase/ServiceCollectionExtensions.cs`

### 4.2 使用 IAccountRepository

接口：

- `GameDataBase/Repositories/IAccountRepository.cs`

常用方法：

- `FindByPlatformUidAsync(platform, platformUid)`
- `GetOrCreateAsync(platform, platformUid)`：幂等；并发创建时会处理唯一约束竞争

示例（伪代码）：

```csharp
var account = await accountRepository.GetOrCreateAsync("default", userName, cancellationToken);
```

当前登录流程已接入（见 `LoginApplicationService`），每次登录都会确保账号存在于表 `account` 中。

---

## 5. 表结构（当前阶段）

表名：`account`

字段（snake_case）：

- `account_id` (uuid, PK)
- `platform` (varchar(32), not null)
- `platform_uid` (varchar(128), not null)
- `created_at` (timestamptz, default now())
- `banned_until` (timestamptz, nullable)

约束：

- 唯一索引：`(platform, platform_uid)`

