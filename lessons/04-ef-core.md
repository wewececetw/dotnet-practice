# 第 4 課：EF Core

## 1. `Add()` 與 `SaveChanges()`

```csharp
db.Orders.Add(new Order { Amount = amount });
db.SaveChanges();
return Ok(db.Orders.ToList());
```

| 動作 | 資料在哪 | Laravel 對照 |
|---|---|---|
| `Add()` | 記憶體（`DbContext` 記著） | `$order->amount = 500;` |
| `SaveChanges()` | 資料庫 | `$order->save();` |

沒寫 `SaveChanges()` 時，從空的資料表查出來是 `[]`。

**面試版：** `Add()` 只是讓 `DbContext` 記住這筆要新增，呼叫 `SaveChanges()` 才會真的送出 `INSERT`。

**我卡過的地方：** 一開始把順序講反，以為 `SaveChanges()` 才放進記憶體。
