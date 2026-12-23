# .NET 練習筆記

我是 Laravel 後端工程師，這裡是我學 C#／ASP.NET Core 的練習紀錄。每個觀念都有程式碼、執行結果、Laravel 對照，以及我卡過的地方。

| 筆記 | 內容 |
|---|---|
| [第 1 課](lessons/01-csharp-basics.md) | `var` 與強型別、`int?` 與 `??`、LINQ 延遲執行 |
| [第 2 課](lessons/02-web-api.md) | Route、請求驗證 |
| [第 3 課](lessons/03-dependency-injection.md) | DI、三種生命週期 |
| [第 4 課](lessons/04-ef-core.md) | EF Core 的 `Add()` 與 `SaveChanges()`、Change Tracking、`AsNoTracking()`、`Include()` |

## 執行

需要 .NET 8 SDK：

```bash
dotnet run
```

API 會跑在 `http://localhost:5080`。

```bash
curl -X POST http://localhost:5080/api/db-orders/500/Ming
```
